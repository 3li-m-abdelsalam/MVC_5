using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Assignment.Contexts;
using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Classes;
using MVC_Assignment.Repositories.Interfaces;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Plan;

namespace MVC_Assignment.Controllers
{
    public class PlansController : Controller
    {
        private IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            //using GymDbContext context = new GymDbContext();
            //var plans = await context.Plans.ToListAsync();
            var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planViewModel = await _planService.GetPlanByIdAsync(id, ct);

            if (planViewModel == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction("Index");
            }
            return View(planViewModel);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan); // Server Side Validation

            var result = await _planService.UpdatePlanAsync(id, plan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan not found or cannot be updated.");
                return RedirectToAction("Index");
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan not found or cannot be updated.";
            }
            return RedirectToAction("Index");
        }
    }
}
