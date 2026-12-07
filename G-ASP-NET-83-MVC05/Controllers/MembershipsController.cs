using G_ASP_NET_83_MVC05.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace G_ASP_NET_83_MVC05.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
    }
}
