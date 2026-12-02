using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserManagementService _service;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(IUserManagementService service, UserManager<ApplicationUser> userManager)
        {
            _service = service;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
            => View(await _service.GetUsersAsync());

        public async Task<IActionResult> Details(string id)
        {
            var vm = await _service.GetForEditAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Roles = (await _service.GetRolesAsync()).Select(x => x.Name).ToList();
            return View(new CreateUserVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = (await _service.GetRolesAsync()).Select(x => x.Name).ToList();
                return View(vm);
            }
            var result = await _service.CreateAsync(vm);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Error);
                ViewBag.Roles = (await _service.GetRolesAsync()).Select(x => x.Name).ToList();
                return View(vm);
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string id)
        {
            var vm = await _service.GetForEditAsync(id);
            if (vm == null) return NotFound();
            ViewBag.Roles = (await _service.GetRolesAsync()).Select(x => x.Name).ToList();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = (await _service.GetRolesAsync()).Select(x => x.Name).ToList();
                return View(vm);
            }
            var result = await _service.UpdateAsync(vm);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Error);
                ViewBag.Roles = (await _service.GetRolesAsync()).Select(x => x.Name).ToList();
                return View(vm);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var currentUserId = _userManager.GetUserId(User)!;
            var result = await _service.DeleteAsync(id, currentUserId);
            if (!result.Success)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Block(string id)
        {
            var currentUserId = _userManager.GetUserId(User)!;
            var result = await _service.BlockAsync(id, currentUserId);
            TempData[result.Success ? "Success" : "Error"] = result.Success ? "User blocked." : result.Error;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Unblock(string id)
        {
            var result = await _service.UnblockAsync(id);
            TempData[result.Success ? "Success" : "Error"] = result.Success ? "User unblocked." : result.Error;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string id)
        {
            if (await _service.GetForEditAsync(id) == null) return NotFound();
            return View(new ResetPasswordVM { Id = id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var result = await _service.ResetPasswordAsync(vm);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Error);
                return View(vm);
            }
            TempData["Success"] = "Password reset successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
