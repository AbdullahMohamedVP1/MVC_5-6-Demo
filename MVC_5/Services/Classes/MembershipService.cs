using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Memberships;

namespace MVC_Demo_S04.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(IMembershipRepository membershipRepository,
                                 IMemberRepository memberRepository,
                                 IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberships = await _membershipRepository.GetAlLMemberShipsWithMemberAndPLanAsync(null, ct);

            return memberships.Select(ms => new MembershipViewModel
            {
                Id = ms.Id,
                MemberId = ms.MemberId,
                MemberName = ms.Member.Name,
                PlanName = ms.Plan.Name,
                StartDate = DateOnly.FromDateTime(ms.StartDate),
                EndDate = DateOnly.FromDateTime(ms.EndDate),
                Status = ms.Status,
                RemainingDays = ms.EndDate <= now ? 0 :
        (int)Math.Ceiling(
            (ms.EndDate - (ms.StartDate > now ? ms.StartDate : now)).TotalDays)
            });
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;

            // "Today or later"
            if (startDate.Date < now.Date)
                return false;

            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            // The member must not have a current or upcoming membership
            if (await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct) is not null)
                return false;

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var current = await _membershipRepository.GetAlLMemberShipsWithMemberAndPLanAsync(
                ms => ms.MemberId == memberId && ms.EndDate > now, ct);

            var target = current.FirstOrDefault();
            if (target is null)
                return false;

            var membership = await _membershipRepository.GetByIdAsync(target.Id, ct);
            if (membership is null)
                return false;

            return await _membershipRepository.DeleteAsync(membership, ct) > 0;
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return plans.Where(p => p.IsActive)
                        .Select(p => new PlanSelectListViewModel { Id = p.Id, Name = p.Name });
        }

        // Only members without a current or upcoming membership
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var busyMemberIds = (await _membershipRepository
                    .GetAlLMemberShipsWithMemberAndPLanAsync(ms => ms.EndDate > now, ct))
                .Select(ms => ms.MemberId)
                .ToHashSet();

            var members = await _memberRepository.GetAllAsync(ct);

            return members.Where(m => !busyMemberIds.Contains(m.Id))
                          .Select(m => new MemberSelectListViewModel { Id = m.Id, Name = m.Name });
        }
    }
}