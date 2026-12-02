using System.Security.Claims;
using CropManagement.BLL.ModelVM.ReviewApproval;
using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    public class ApprovalsController : Controller
    {
        private readonly IMakerCheckerService _makerCheckerService;

        public ApprovalsController(IMakerCheckerService makerCheckerService)
        {
            _makerCheckerService = makerCheckerService;
        }

        // Checker screen: all pending requests
        [Authorize(Roles = "Checker,Admin")]
        public async Task<IActionResult> Index()
        {
            var pendingRequests = await _makerCheckerService.GetPendingRequestsAsync();
            return View(pendingRequests);
        }

        // Maker screen: my own requests and their status
        // (add [Authorize(Roles = "Maker,Admin")] once Identity is ready)
        public async Task<IActionResult> MyRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Maker-User-1";
            var myRequests = await _makerCheckerService.GetMyRequestsAsync(userId);
            return View(myRequests);
        }

        [Authorize(Roles = "Checker,Admin")]
        public async Task<IActionResult> Details(int id)
        {
            var request = await _makerCheckerService.GetRequestByIdAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Checker,Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var checkerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Checker-User-2";
            var checkerName = User.Identity?.Name ?? "Checker";

            var result = await _makerCheckerService.ApproveRequestAsync(id, checkerId, checkerName);

            if (result.Item1) TempData["SuccessMessage"] = result.Item2;
            else TempData["ErrorMessage"] = result.Item2;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Checker,Admin")]
        public async Task<IActionResult> Reject(ReviewApprovalVM model)
        {
            var checkerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Checker-User-2";
            var checkerName = User.Identity?.Name ?? "Checker";

            var result = await _makerCheckerService.RejectRequestAsync(
                model.RequestId, checkerId, checkerName, model.RejectionReason);

            if (result.Item1) TempData["SuccessMessage"] = result.Item2;
            else TempData["ErrorMessage"] = result.Item2;

            return RedirectToAction(nameof(Index));
        }
    }
}
