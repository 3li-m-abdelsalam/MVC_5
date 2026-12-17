using Microsoft.AspNetCore.Mvc;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Memberships;
using System.Diagnostics;
using System.Security.Policy;

namespace MVC_Assignment.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var membershipts = await _membershipService.GetAllMembershipsAsync(ct);
            return View(membershipts);
        }
    }
}
