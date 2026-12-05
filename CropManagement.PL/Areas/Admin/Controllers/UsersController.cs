using System.Text;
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

        private const int PageSize = 8;

        public async Task<IActionResult> Index(string? q, int page = 1)
        {
            var all = await _service.GetUsersAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(u =>
                    u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    u.Role.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var total = all.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.Q = q;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total = total;
            return View(all.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> ExportCsv()
        {
            var users = await _service.GetUsersAsync();
            var rows = new List<string> { "Full name,Email,Role,Locked out" };
            rows.AddRange(users.Select(user =>
                $"{EscapeCsv(user.FullName)},{EscapeCsv(user.Email)},{EscapeCsv(user.Role)},{user.IsLockedOut}"));

            var content = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(string.Join(Environment.NewLine, rows)))
                .ToArray();
            return File(content, "text/csv", $"agrichain-users-{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        private static string EscapeCsv(string value)
        {
            if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
                value = "'" + value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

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

        [HttpGet]
        [ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(string id)
        {
            var user = (await _service.GetUsersAsync()).FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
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
            TempData["Success"] = "User account deleted.";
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

            var administrator = await _userManager.GetUserAsync(User);
            if (administrator == null) return Challenge();
            if (!await _userManager.CheckPasswordAsync(administrator, vm.CurrentPassword))
            {
                ModelState.AddModelError(nameof(vm.CurrentPassword), "Your current password is incorrect.");
                return View(vm);
            }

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
