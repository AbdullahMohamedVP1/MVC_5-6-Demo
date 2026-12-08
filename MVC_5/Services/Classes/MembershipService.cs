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
            var memberships = await _membershipRepository.GetAlLMemberShipsWithMemberAndPLanAsync(null, ct);

            return memberships.Select(ms => new MembershipViewModel
            {
                Id = ms.Id,
                MemberName = ms.Member.Name,
                PlanName = ms.Plan.Name,
                StartDate = ms.StartDate.ToShortDateString(),
                EndDate = ms.EndDate.ToShortDateString(),
                Status = ms.Status
            });
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var startDate = model.StartDate ?? DateTime.Now;
            var endDate = startDate.AddDays(plan.DurationDays);

            // The member can not have two overlapping memberships
            var hasOverlap = await _membershipRepository.AnyAsync(
                ms => ms.MemberId == model.MemberId &&
                      ms.StartDate < endDate &&
                      ms.EndDate > startDate, ct);
            if (hasOverlap)
                return false;

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = endDate
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return plans.Where(p => p.IsActive)
                        .Select(p => new PlanSelectListViewModel { Id = p.Id, Name = p.Name });
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return members.Select(m => new MemberSelectListViewModel { Id = m.Id, Name = m.Name });
        }
    }
}