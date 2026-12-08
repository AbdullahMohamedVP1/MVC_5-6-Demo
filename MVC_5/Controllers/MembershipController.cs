using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Memberships;

namespace MVC_Demo_S04.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
        #endregion

        #region Create [GET & POST]
        // Membership/Create?memberId=5 (the Members pages link here with memberId)
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await LoadDropDownsAsync(ct);
            return View(new CreateMembershipViewModel { MemberId = memberId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Membership can not be created");
                await LoadDropDownsAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Membership created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        private async Task LoadDropDownsAsync(CancellationToken ct)
        {
            var plans = await _membershipService.GetPlansForDropDownAsync(ct);
            var members = await _membershipService.GetMembersForDropDownAsync(ct);

            ViewBag.Plans = new SelectList(plans, "Id", "Name");
            ViewBag.Members = new SelectList(members, "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership cancelled successfully";
            else
                TempData["ErrorMessage"] = "Membership can not be cancelled";

            return RedirectToAction(nameof(Index));
        }
    }
}