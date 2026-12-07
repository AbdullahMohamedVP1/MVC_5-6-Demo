using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Plans;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Repositories.Classes;

namespace MVC_Demo_S04.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Name = p.Name,
                IsActive = p.IsActive,
                Price = p.Price
            }).OrderBy(planRepository => planRepository.DurationDays);
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);

            if (plan is null || !plan.IsActive)
                return null;

            if (await HasCurrentMembershipAsync(planId, ct))
                return null;

            return new UpdatePlanViewModel()
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        private async Task<bool> HasCurrentMembershipAsync(int planId, CancellationToken ct)
        {
            var hasCurrentMembership = await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
            return hasCurrentMembership;

        }
        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentMembershipAsync(id, ct))
                return false;

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipAsync(planId, ct)))
                return false;

            //Active => Inactive , Inactive => Active
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;

        }
    }
}