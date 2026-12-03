using C48GYM_System_FrontRepo.Models;

namespace C48GYM_System_FrontRepo.Services
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAllPlans();
        PlanEditViewModel? GetPlanForEdit(int id);
        ServiceResult UpdatePlan(int id, PlanEditViewModel model);
        ServiceResult ToggleStatus(int id);
    }
}
