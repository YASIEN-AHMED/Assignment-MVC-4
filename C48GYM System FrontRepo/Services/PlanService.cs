using C48GYM_System_FrontRepo.Models;
using C48GYM_System_FrontRepo.Repositories;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;

        public PlanService(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            DateTime now = DateTime.Now;

            return _planRepository.GetAll()
                .OrderBy(plan => plan.Name)
                .Select(plan => new PlanViewModel
                {
                    Id = plan.Id,
                    Name = plan.Name,
                    Description = plan.Description,
                    DurationDays = plan.DurationDays,
                    Price = plan.Price,
                    IsActive = plan.IsActive,
                    IsLocked = plan.Memberships.Any(membership => membership.EndDate > now)
                })
                .ToList();
        }

        public PlanEditViewModel? GetPlanForEdit(int id)
        {
            Plan? plan = _planRepository.GetById(id);

            if (plan is null)
            {
                return null;
            }

            return new PlanEditViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };
        }

        public ServiceResult UpdatePlan(int id, PlanEditViewModel model)
        {
            Plan? plan = _planRepository.GetById(id);

            if (plan is null)
            {
                return ServiceResult.NotFound();
            }

            if (!plan.IsActive)
            {
                return ServiceResult.Invalid("Inactive plans cannot be edited.");
            }

            if (_planRepository.HasActiveMemberships(id))
            {
                return ServiceResult.Invalid("This plan has active or upcoming memberships and cannot be edited.");
            }

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;

            try
            {
                _planRepository.Update(plan);
                _planRepository.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return ServiceResult.Invalid("The plan could not be saved. Please try again.");
            }

            return ServiceResult.Success("Plan updated successfully.");
        }

        public ServiceResult ToggleStatus(int id)
        {
            Plan? plan = _planRepository.GetById(id);

            if (plan is null)
            {
                return ServiceResult.NotFound();
            }

            if (plan.IsActive && _planRepository.HasActiveMemberships(id))
            {
                return ServiceResult.Invalid("This plan has active or upcoming memberships and cannot be deactivated.");
            }

            plan.IsActive = !plan.IsActive;

            try
            {
                _planRepository.Update(plan);
                _planRepository.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return ServiceResult.Invalid("The plan status could not be changed. Please try again.");
            }

            return ServiceResult.Success(plan.IsActive
                ? "Plan activated successfully."
                : "Plan deactivated successfully.");
        }
    }
}
