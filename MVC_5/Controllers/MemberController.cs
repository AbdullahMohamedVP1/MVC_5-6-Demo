
using Microsoft.AspNetCore.Mvc;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Members;

namespace MVC_Demo_S04.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return base.View(members);
        }
        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);

            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return base.View(memberViewModel);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return base.View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "A Member can not be created");
                return base.View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _memberService.GetMemberToUpdateAsync(id, ct);

            if (model is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return base.View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            UpdateMemberViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return base.View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Member failed to be edited");
                return base.View(model);
            }

            TempData["SuccessMessage"] = "Member edited successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var model = await _memberService.GetMemberToDeleteAsync(id, ct);

            if (model is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return base.View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Member deleted successfully";
            else
                TempData["ErrorMessage"] = "Member can not be deleted";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
