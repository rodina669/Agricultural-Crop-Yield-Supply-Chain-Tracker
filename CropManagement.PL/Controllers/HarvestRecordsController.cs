using System.Text;
using CropManagement.BLL.ModelVM.HarvestRecordVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class HarvestRecordsController : Controller
    {
        private readonly IHarvestRecordService harvestRecordService;
        private readonly CropManagementDbContext context;
        private readonly IAdminActivityNotificationService notifications;

        public HarvestRecordsController(
            IHarvestRecordService harvestRecordService,
            CropManagementDbContext context,
            IAdminActivityNotificationService notifications)
        {
            this.harvestRecordService = harvestRecordService;
            this.context = context;
            this.notifications = notifications;
        }

        // 1. صفحة عرض كل سجلات الحصاد (Index)
        private const int PageSize = 8;

        public IActionResult Index(string? q, int page = 1)
        {
            var result = harvestRecordService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllHarvestRecordVM>());
            }

            var full = result.Item3 ?? new List<GetAllHarvestRecordVM>();
            ViewBag.TotalQuantity = full.Sum(h => h.Quantity);
            ViewBag.QuantityUnit = full.Select(h => h.Unit).Distinct().Count() == 1 && full.Count > 0
                ? full[0].Unit
                : "";

            var all = full;
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(h =>
                    h.CropType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (h.FarmName ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    h.Unit.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var ordered = all.OrderByDescending(h => h.HarvestDate).ToList();
            var total = ordered.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.Q = q;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total = total;
            return View(ordered.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        // 2. صفحة تفاصيل سجل حصاد واحد (Details)
        [HttpGet]
        public IActionResult ExportCsv(string? q)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var result = harvestRecordService.GetAll();
            var all = result.Item3 ?? new List<GetAllHarvestRecordVM>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(h =>
                    h.CropType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (h.FarmName ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    h.Unit.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var csv = new StringBuilder();
            csv.AppendLine("Id,CropType,Farm,HarvestDate,Quantity,Unit");
            foreach (var h in all.OrderByDescending(x => x.HarvestDate))
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    h.ID.ToString(), Csv(h.CropType.ToString()), Csv(h.FarmName ?? ""),
                    h.HarvestDate.ToString("yyyy-MM-dd"), h.Quantity.ToString("0.##"), Csv(h.Unit)
                }));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "harvest-records.csv");
        }

        private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        public IActionResult Details(int id)
        {
            var result = harvestRecordService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            return View(result.Item3);
        }

        // 3. صفحة إضافة سجل حصاد جديد (Create - Get)
        [HttpGet]
        public IActionResult Create()
        {
            LoadCropsDropdown();
            return View();
        }

        // حفظ سجل الحصاد الجديد (Create - Post)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateHarvestRecordVM recordVM)
        {
            if (!ModelState.IsValid)
            {
                LoadCropsDropdown();
                return View(recordVM);
            }

            var result = harvestRecordService.Create(recordVM);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error creating harvest record");
                LoadCropsDropdown();
                return View(recordVM);
            }

            if (User.IsInRole("Employee"))
                await notifications.NotifyEmployeeChangeAsync("harvest record", "created", User.Identity?.Name);
            TempData["Success"] = "Harvest record created successfully.";
            return RedirectToAction("Index");
        }

        // 4. صفحة تعديل سجل حصاد (Edit - Get)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = harvestRecordService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditHarvestRecordVM
            {
                ID = result.Item3.ID,
                HarvestDate = result.Item3.HarvestDate,
                Quantity = result.Item3.Quantity,
                Unit = result.Item3.Unit,
                CropId = result.Item3.CropId,
                ImageName = result.Item3.ImageName
            };

            ViewBag.HarvestRecordId = id;
            LoadCropsDropdown(editVM.CropId);
            return View(editVM);
        }

        // حفظ التعديلات (Edit - Post)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditHarvestRecordVM editRecord, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.HarvestRecordId = id;
                LoadCropsDropdown(editRecord.CropId);
                return View(editRecord);
            }

            var existing = harvestRecordService.Details(id);
            if (existing.Item1 == true || existing.Item3 == null)
                return NotFound();
            var hasRecordChanges = existing.Item3.HarvestDate != editRecord.HarvestDate
                || existing.Item3.Quantity != editRecord.Quantity
                || existing.Item3.Unit != editRecord.Unit
                || existing.Item3.CropId != editRecord.CropId;

            var result = harvestRecordService.Edit(editRecord, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error updating harvest record");
                ViewBag.HarvestRecordId = id;
                LoadCropsDropdown(editRecord.CropId);
                return View(editRecord);
            }

            if (User.IsInRole("Employee") && hasRecordChanges)
                await notifications.NotifyEmployeeChangeAsync("harvest record", "updated", User.Identity?.Name);
            TempData["Success"] = "Harvest record updated successfully.";
            return RedirectToAction("Index");
        }

        // 5. صفحة تأكيد الحذف (Delete - Get)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = harvestRecordService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            ViewBag.HarvestRecordId = id;
            return View(result.Item3);
        }

        // تنفيذ الحذف الفعلي (Delete - Post)
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = harvestRecordService.Delete(id);
            if (result.Item1 == true)
            {
                TempData["Error"] = result.Item2 ?? "Could not delete the harvest record.";
                return RedirectToAction("Index");
            }

            if (User.IsInRole("Employee"))
                await notifications.NotifyEmployeeChangeAsync("harvest record", "deleted", User.Identity?.Name);
            TempData["Success"] = "Harvest record deleted successfully.";
            return RedirectToAction("Index");
        }

        // دالة مساعدة لتحميل قائمة المحاصيل في Dropdown
        private void LoadCropsDropdown(int? includeCropId = null)
        {
            var crops = context.Crops
                .Where(c => c.IsDelete != true && c.GrowthStage != GrowthStage.Harvested)
                .Select(c => new { c.ID, c.CropType, c.GrowthStage })
                .ToList();

            if (includeCropId.HasValue && crops.All(c => c.ID != includeCropId.Value))
            {
                var current = context.Crops
                    .Where(c => c.ID == includeCropId.Value)
                    .Select(c => new { c.ID, c.CropType, c.GrowthStage })
                    .FirstOrDefault();
                if (current != null) crops.Add(current);
            }

            var options = crops
                .OrderBy(c => c.CropType)
                .Select(c => new { c.ID, DisplayName = c.CropType + " \u2014 " + GrowthStageLabel(c.GrowthStage) })
                .ToList();

            ViewBag.Crops = new SelectList(options, "ID", "DisplayName");
        }

        private static string GrowthStageLabel(GrowthStage stage) => stage switch
        {
            GrowthStage.ReadyToHarvest => "Ready to Harvest",
            _ => stage.ToString()
        };

        protected override void Dispose(bool disposing)
        {
            if (disposing) context.Dispose();
            base.Dispose(disposing);
        }
    }
}
