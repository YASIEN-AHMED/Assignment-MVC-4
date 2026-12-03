using C48GYM_System_FrontRepo.Models;
using C48GYM_System_FrontRepo.Services;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult Index()
        {
            IEnumerable<PlanViewModel> plans = _planService.GetAllPlans();

            return View(plans);
        }

        public IActionResult Edit(int id)
        {
            PlanEditViewModel? model = _planService.GetPlanForEdit(id);

            if (model is null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PlanEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ServiceResult result = _planService.UpdatePlan(id, model);

            if (result.Status == ServiceResultStatus.NotFound)
            {
                return NotFound();
            }

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message!);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Activate(int id)
        {
            ServiceResult result = _planService.ToggleStatus(id);

            if (result.Status == ServiceResultStatus.NotFound)
            {
                return NotFound();
            }

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
