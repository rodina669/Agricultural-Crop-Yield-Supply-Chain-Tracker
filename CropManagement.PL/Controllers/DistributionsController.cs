using System.Text;
using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class DistributionsController : Controller
    {
        private readonly IDistributionService _service;
        private readonly IAdminActivityNotificationService _notifications;

        public DistributionsController(IDistributionService service, IAdminActivityNotificationService notifications)
        {
            _service = service;
            _notifications = notifications;
        }

        private const int PageSize = 8;

        public async Task<IActionResult> Index(string? q, int? distributorId, int page = 1)
        {
            var all = await _service.GetAllAsync();
            ViewBag.TotalQuantity = all.Sum(d => d.Quantity);
            ViewBag.Distributors = all
                .GroupBy(d => new { d.DistributorId, d.DistributorName })
                .Select(g => new LookupItemVM { Id = g.Key.DistributorId, Text = g.Key.DistributorName })
                .OrderBy(x => x.Text)
                .ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(d =>
                    d.CropName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    d.FarmName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    d.DistributorName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (distributorId.HasValue && distributorId.Value > 0)
                all = all.Where(d => d.DistributorId == distributorId.Value).ToList();

            var ordered = all.OrderByDescending(d => d.Date).ToList();
            var total = ordered.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.Q = q;
            ViewBag.DistributorId = distributorId;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total = total;
            return View(ordered.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> ExportCsv(string? q)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var all = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(d =>
                    d.CropName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    d.DistributorName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var csv = new StringBuilder();
            csv.AppendLine("Id,Crop,Distributor,Quantity,Unit,Date");
            foreach (var d in all.OrderByDescending(x => x.Date))
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    d.Id.ToString(), Csv(d.CropName), Csv(d.DistributorName),
                    d.Quantity.ToString("0.##"), Csv(d.Unit), d.Date.ToString("yyyy-MM-dd")
                }));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "distributions.csv");
        }

        private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var vm = await _service.GetDetailsAsync(id.Value);
            if (vm == null) return NotFound();
            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new DistributionVM();
            await FillListsAsync(vm);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DistributionVM vm)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _service.CreateAsync(vm);
                if (success)
                {
                    if (User.IsInRole("Employee"))
                        await _notifications.NotifyEmployeeChangeAsync("distribution", "created", User.Identity?.Name);
                    TempData["Success"] = "Distribution created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error!);
            }
            await FillListsAsync(vm);
            return View(vm);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var vm = await _service.GetByIdAsync(id.Value);
            if (vm == null) return NotFound();
            await FillListsAsync(vm);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DistributionVM vm)
        {
            if (id != vm.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _service.GetByIdAsync(id);
                if (existing == null) return NotFound();
                var hasRecordChanges = existing.HarvestRecordId != vm.HarvestRecordId
                    || existing.DistributorId != vm.DistributorId
                    || existing.Quantity != vm.Quantity
                    || existing.Date != vm.Date;

                var (success, error) = await _service.UpdateAsync(vm);
                if (success)
                {
                    if (User.IsInRole("Employee") && hasRecordChanges)
                        await _notifications.NotifyEmployeeChangeAsync("distribution", "updated", User.Identity?.Name);
                    TempData["Success"] = "Distribution updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error!);
            }
            await FillListsAsync(vm);
            return View(vm);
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
            var success = await _service.DeleteAsync(id);
            if (!success)
            {
                TempData["Error"] = "Could not delete the distribution.";
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Employee"))
                await _notifications.NotifyEmployeeChangeAsync("distribution", "deleted", User.Identity?.Name);
            TempData["Success"] = "Distribution deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task FillListsAsync(DistributionVM vm)
        {
            vm.Harvests = await _service.GetHarvestOptionsAsync();
            vm.Distributors = await _service.GetDistributorOptionsAsync();
        }
    }
}
