using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Classes;
using MVC_Assignment.Repositories.Interfaces;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Plan;
using System.Numerics;

namespace MVC_Assignment.Services.Classes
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
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {

            var plans = await _planRepository.GetAllPlansAsync(ct);

            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();

            return planViewModels;
        }

        public async Task<EditPlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {

            var plan = await _planRepository.GetById(id, ct);

            if (plan == null || !plan.IsActive)
            {
                return null;
            }

            var flag = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            {
                return null;
            }

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return planViewModel;

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetById(id, ct);
            if (plan == null)
            {
                return false;
            }

            var flag = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel planViewModel, CancellationToken ct = default)
        {
            var planFromDb = await _planRepository.GetById(id, ct);
            if (planFromDb == null || !planFromDb.IsActive)
            {
                return false;
            }

            var flag = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            {
                return false;
            }

            planFromDb.Price = planViewModel.Price;
            planFromDb.Description = planViewModel.Description;
            planFromDb.DurationDays = planViewModel.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;

            // Save changes to the database
            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
