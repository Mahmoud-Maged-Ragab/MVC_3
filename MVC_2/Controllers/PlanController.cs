using Microsoft.AspNetCore.Mvc;
using MVC_2.Repository.Interfaces;
using MVC_2.Repository.Classes;
namespace MVC_2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanController(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return View(plans);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetPlanbyIdAsync(id, cancellationToken);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Cannot be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentMemberShipsAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
            if (hascurrentMemberShipsAsync)
            {
                TempData["ErrorMessage"] = "Plan Cannot be Edited";

                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

    }
}
 