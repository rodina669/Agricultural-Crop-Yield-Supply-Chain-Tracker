using CropManagement.BLL.ModelVM.ReviewApproval;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class ApprovalsController : Controller
    {
        private readonly IMakerCheckerService _makerCheckerService;

        public ApprovalsController(IMakerCheckerService makerCheckerService)
        {
            _makerCheckerService = makerCheckerService;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var allRequests = await _makerCheckerService.GetAllRequestsAsync();
            var pendingRequests = allRequests
                .Where(request => request.Status == ApprovalStatus.Pending)
                .ToList();
            ViewBag.PendingCount = pendingRequests.Count;
            ViewBag.ApprovedCount = allRequests.Count(request => request.Status == ApprovalStatus.Approved);
            ViewBag.RejectedCount = allRequests.Count(request => request.Status == ApprovalStatus.Rejected);
            ViewBag.ReviewedRequests = allRequests
                .Where(request => request.Status != ApprovalStatus.Pending)
                .ToList();
            return View(pendingRequests);
        }

        // Employee screen: my own requests and their status
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> MyRequests()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                ?? throw new InvalidOperationException("The authenticated user has no identifier.");
            var myRequests = await _makerCheckerService.GetMyRequestsAsync(userId);
            return View(myRequests);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int id)
        {
            var request = await _makerCheckerService.GetRequestByIdAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var checkerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                ?? throw new InvalidOperationException("The authenticated user has no identifier.");
            var checkerName = User.Identity?.Name;

            var result = await _makerCheckerService.ApproveRequestAsync(id, checkerId, checkerName);

            if (result.Item1) TempData["SuccessMessage"] = result.Item2;
            else TempData["ErrorMessage"] = result.Item2;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(ReviewApprovalVM model)
        {
            var checkerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                ?? throw new InvalidOperationException("The authenticated user has no identifier.");
            var checkerName = User.Identity?.Name;

            var result = await _makerCheckerService.RejectRequestAsync(
                model.RequestId, checkerId, checkerName, model.RejectionReason);

            if (result.Item1) TempData["SuccessMessage"] = result.Item2;
            else TempData["ErrorMessage"] = result.Item2;

            return RedirectToAction(nameof(Index));
        }
    }
}
