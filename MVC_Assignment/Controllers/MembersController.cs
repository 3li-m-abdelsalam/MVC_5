using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Member;
using System.Security.Policy;

namespace MVC_Assignment.Controllers
{
    public class MembersController : Controller
    {
        private IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // List all members
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetails is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction("Index");
            }
            return View(memberDetails);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel CreateMemberViewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(CreateMemberViewModel);
            }

            var result = await _memberService.CreateMemberAsync(CreateMemberViewModel, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Member created successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create member. Email or Phone already exist.";
                return View(CreateMemberViewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var memberToUpdate = await _memberService.GetMemberToUpdate(id, ct);
            if(memberToUpdate is null)
            {
                TempData["ErrorMessage"] = $"Member is not found.";
                return RedirectToAction("Index");
            }
            return View(memberToUpdate);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel updateMemberViewModel, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
                return View(updateMemberViewModel);
            }

            var result = await _memberService.UpdateMemberAsync(id, updateMemberViewModel, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update member. Email or Phone already exist.";
                return View(updateMemberViewModel);

            }
            else
            {
                TempData["SuccessMessage"] = "Member updated successfully.";
                return RedirectToAction("Details", new { id = id });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member, This member has active memberships.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}
