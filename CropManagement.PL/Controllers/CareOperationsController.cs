using System.Text;
using CropManagement.BLL.ModelVM.CareOperationVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class CareOperationsController : Controller
    {
        private readonly ICareOperationService careOperationService;
        private readonly CropManagementDbContext context;
        private readonly IAdminActivityNotificationService notifications;

        public CareOperationsController(
            ICareOperationService careOperationService,
            CropManagementDbContext context,
            IAdminActivityNotificationService notifications)
        {
            this.careOperationService = careOperationService;
            this.context = context;
            this.notifications = notifications;
        }

        // 1. صفحة عرض كل عمليات العناية (Index)
        private const int PageSize = 8;

        // Index with server-side search / filter / paging over database results.
        public IActionResult Index(string? q, CareType? type, int page = 1)
        {
            var result = careOperationService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllCareOperationVM>());
            }

            var all = result.Item3 ?? new List<GetAllCareOperationVM>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(o =>
                    o.Type.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.CropType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (o.FarmName ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (o.Notes ?? "").Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (type.HasValue)
                all = all.Where(o => o.Type == type.Value).ToList();

            var total = all.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.Q = q;
            ViewBag.Type = type;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total = total;
            ViewBag.Irrigation = all.Count(o => o.Type == CareType.Irrigation);
            ViewBag.Fertilizing = all.Count(o => o.Type == CareType.Fertilizing);
            return View(all.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        // 2. صفحة تفاصيل عملية عناية واحدة (Details)
        [HttpGet]
        public IActionResult ExportCsv(string? q, CareType? type)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var result = careOperationService.GetAll();
            var all = result.Item3 ?? new List<GetAllCareOperationVM>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(o =>
                    o.Type.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.CropType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (o.FarmName ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (o.Notes ?? "").Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (type.HasValue)
                all = all.Where(o => o.Type == type.Value).ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Id,Type,Crop,Farm,Date,Notes");
            foreach (var o in all)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    o.ID.ToString(), Csv(o.Type.ToString()), Csv(o.CropType.ToString()),
                    Csv(o.FarmName ?? ""), o.Date.ToString("yyyy-MM-dd"), Csv(o.Notes ?? "")
                }));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "care-operations.csv");
        }

        private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        public IActionResult Details(int id)
        {
            var result = careOperationService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            return View(result.Item3);
        }

        // 3. صفحة إضافة عملية عناية جديدة (Create - Get)
        [HttpGet]
        public IActionResult Create()
        {
            LoadCropsDropdown();
            return View();
        }

        // حفظ عملية العناية الجديدة (Create - Post)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCareOperationVM operationVM)
        {
            if (!ModelState.IsValid)
            {
                LoadCropsDropdown();
                return View(operationVM);
            }

            var result = careOperationService.Create(operationVM);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error creating care operation");
                LoadCropsDropdown();
                return View(operationVM);
            }

            if (User.IsInRole("Employee"))
                await notifications.NotifyEmployeeChangeAsync("care operation", "created", User.Identity?.Name);
            TempData["Success"] = "Care operation created successfully.";
            return RedirectToAction("Index");
        }

        // 4. صفحة تعديل عملية عناية (Edit - Get)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = careOperationService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditCareOperationVM
            {
                ID = result.Item3.ID,
                Type = result.Item3.Type,
                Date = result.Item3.Date,
                Notes = result.Item3.Notes,
                CropId = result.Item3.CropId
            };

            ViewBag.CareOperationId = id;
            LoadCropsDropdown(editVM.CropId);
            return View(editVM);
        }

        // حفظ التعديلات (Edit - Post)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCareOperationVM editOperation, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CareOperationId = id;
                LoadCropsDropdown(editOperation.CropId);
                return View(editOperation);
            }

            var existing = careOperationService.Details(id);
            if (existing.Item1 == true || existing.Item3 == null)
                return NotFound();

            var hasRecordChanges = existing.Item3.Type != editOperation.Type
                || existing.Item3.Date != editOperation.Date
                || existing.Item3.Notes != editOperation.Notes
                || existing.Item3.CropId != editOperation.CropId;
            var result = careOperationService.Edit(editOperation, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error updating care operation");
                ViewBag.CareOperationId = id;
                LoadCropsDropdown(editOperation.CropId);
                return View(editOperation);
            }

            if (User.IsInRole("Employee") && hasRecordChanges)
                await notifications.NotifyEmployeeChangeAsync("care operation", "updated", User.Identity?.Name);
            TempData["Success"] = "Care operation updated successfully.";
            return RedirectToAction("Index");
        }

        // 5. صفحة تأكيد الحذف (Delete - Get)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = careOperationService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            ViewBag.CareOperationId = id;
            return View(result.Item3);
        }

        // تنفيذ الحذف الفعلي (Delete - Post)
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = careOperationService.Delete(id);
            if (result.Item1 == true)
            {
                TempData["Error"] = result.Item2 ?? "Could not delete the care operation.";
                return RedirectToAction("Index");
            }

            if (User.IsInRole("Employee"))
                await notifications.NotifyEmployeeChangeAsync("care operation", "deleted", User.Identity?.Name);
            TempData["Success"] = "Care operation deleted successfully.";
            return RedirectToAction("Index");
        }

        // دالة مساعدة لتحميل قائمة المحاصيل في Dropdown
        private void LoadCropsDropdown(int? includeCropId = null)
        {
            var crops = context.Crops
                .Where(c => c.IsDelete != true && c.GrowthStage != GrowthStage.ReadyToHarvest && c.GrowthStage != GrowthStage.Harvested)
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
