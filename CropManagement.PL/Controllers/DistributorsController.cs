using System.Text;
using CropManagement.BLL;
using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class DistributorsController : Controller
    {
        private readonly IDistributorService _service;
        private readonly CropManagementDbContext _db;
        private readonly IAdminActivityNotificationService _notifications;

        public DistributorsController(
            IDistributorService service,
            CropManagementDbContext db,
            IAdminActivityNotificationService notifications)
        {
            _service = service;
            _db = db;
            _notifications = notifications;
        }

        private const int PageSize = 8;

        public async Task<IActionResult> Index(string? q, CropManagement.DAL.Enums.DistributorType? type, int page = 1, string view = "cards")
        {
            var all = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(d =>
                    d.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    d.Contact.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (type.HasValue)
                all = all.Where(d => d.Type == type.Value).ToList();

            var total = all.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.Q = q;
            ViewBag.Type = type;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total = total;
            ViewBag.View = view == "table" ? "table" : "cards";
            ViewBag.MarketCount = all.Count(d => d.Type == CropManagement.DAL.Enums.DistributorType.Market);
            ViewBag.StoreCount = all.Count(d => d.Type == CropManagement.DAL.Enums.DistributorType.Store);
            ViewBag.DistributionCounts = _db.Distributions
                .Where(d => d.IsDelete != true)
                .GroupBy(d => d.DistributorId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionary(x => x.Key, x => x.Count);
            return View(all.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> ExportCsv(string? q, CropManagement.DAL.Enums.DistributorType? type)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var all = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(d =>
                    d.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    d.Contact.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (type.HasValue)
                all = all.Where(d => d.Type == type.Value).ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Id,Name,Type,Contact");
            foreach (var d in all)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    d.Id.ToString(), Csv(d.Name), Csv(d.Type?.ToString() ?? ""), Csv(d.Contact)
                }));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "distributors.csv");
        }

        private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var vm = await _service.GetDetailsAsync(id.Value);
            if (vm == null) return NotFound();
            return View(vm);
        }

        public IActionResult Create() => View(new DistributorVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DistributorVM vm)
        {
            if (!RecordImageCatalog.IsAllowed("Distributor", vm.ImageName))
                ModelState.AddModelError(nameof(vm.ImageName), "Choose a distributor image from the available options.");
            if (!ModelState.IsValid) return View(vm);
            var (success, error) = await _service.CreateAsync(vm);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error ?? "Could not create the distributor.");
                return View(vm);
            }
            if (User.IsInRole("Employee"))
                await _notifications.NotifyEmployeeChangeAsync("distributor", "created", User.Identity?.Name);
            TempData["Success"] = "Distributor created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var vm = await _service.GetByIdAsync(id.Value);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DistributorVM vm)
        {
            if (id != vm.Id) return NotFound();
            if (!RecordImageCatalog.IsAllowed("Distributor", vm.ImageName))
                ModelState.AddModelError(nameof(vm.ImageName), "Choose a distributor image from the available options.");
            if (!ModelState.IsValid) return View(vm);

            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var hasRecordChanges = !string.Equals(existing.Name, vm.Name, StringComparison.Ordinal)
                || existing.Type != vm.Type
                || !string.Equals(existing.Contact, vm.Contact, StringComparison.Ordinal);

            var (success, error) = await _service.UpdateAsync(vm);
            if (!success)
            {
                if (error == "Distributor not found.") return NotFound();
                ModelState.AddModelError(string.Empty, error ?? "Could not update the distributor.");
                return View(vm);
            }
            if (User.IsInRole("Employee") && hasRecordChanges)
                await _notifications.NotifyEmployeeChangeAsync("distributor", "updated", User.Identity?.Name);
            TempData["Success"] = "Distributor updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var vm = await _service.GetDetailsAsync(id.Value);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _service.DeleteAsync(id);
            if (!success)
            {
                ModelState.AddModelError("", error!);
                var vm = await _service.GetDetailsAsync(id);
                if (vm == null) return NotFound();
                return View("Delete", vm);
            }
            if (User.IsInRole("Employee"))
                await _notifications.NotifyEmployeeChangeAsync("distributor", "deleted", User.Identity?.Name);
            TempData["Success"] = "Distributor deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}