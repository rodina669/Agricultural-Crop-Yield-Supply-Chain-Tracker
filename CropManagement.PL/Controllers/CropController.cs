using System.Text;
using CropManagement.BLL.ModelVM.Crops;
using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class CropController : Controller
    {
        private readonly ICropService _cropService;
        private readonly IFarmService _farmService;
        private readonly IAdminActivityNotificationService _notifications;

        public CropController(
            ICropService cropService,
            IFarmService farmService,
            IAdminActivityNotificationService notifications)
        {
            _cropService = cropService;
            _farmService = farmService;
            _notifications = notifications;
        }

        private const int PageSize = 8;

        public IActionResult Index(string? q, GrowthStage? stage, int page = 1, string view = "cards")
        {
            var result = _cropService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllCropVM>());
            }

            var all = result.Item3 ?? new List<GetAllCropVM>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(c => c.CropType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (stage.HasValue)
                all = all.Where(c => c.GrowthStage == stage.Value).ToList();

            var total = all.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.Q = q;
            ViewBag.Stage = stage;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total = total;
            ViewBag.View = view == "table" ? "table" : "cards";
            ViewBag.InProgress = all.Count(c => c.GrowthStage != GrowthStage.Harvested);
            ViewBag.Growing = all.Count(c => c.GrowthStage == GrowthStage.Growing);
            ViewBag.Ready = all.Count(c => c.GrowthStage == GrowthStage.ReadyToHarvest);
            ViewBag.Harvested = all.Count(c => c.GrowthStage == GrowthStage.Harvested);
            ViewBag.FarmCount = all.Select(c => c.FarmId).Where(id => id > 0).Distinct().Count();
            return View(all.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        [HttpGet]
        public IActionResult ExportCsv(string? q, GrowthStage? stage)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var result = _cropService.GetAll();
            var all = result.Item3 ?? new List<GetAllCropVM>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(c => c.CropType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (stage.HasValue)
                all = all.Where(c => c.GrowthStage == stage.Value).ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Id,CropType,Farm,PlantingDate,ExpectedHarvestDate,GrowthStage");
            foreach (var c in all)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    c.ID.ToString(),
                    Csv(c.CropType.ToString()),
                    Csv(c.FarmName),
                    c.PlantingDate.ToString("yyyy-MM-dd"),
                    c.ExpectedHarvestDate.ToString("yyyy-MM-dd"),
                    Csv(c.GrowthStage.ToString())
                }));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "crops.csv");
        }

        private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        public IActionResult Details(int id)
        {
            var result = _cropService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            return View(result.Item3);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadFarmsDropdown();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(CreatCropVM cropVM)
        {
            if (!ModelState.IsValid)
            {
                LoadFarmsDropdown();
                return View("Create", cropVM);
            }

            var result = _cropService.Creat(cropVM);
            if (result.Item1 == true)
            {
                ModelState.AddModelError(string.Empty, result.Item2 ?? "Error creating crop.");
                LoadFarmsDropdown();
                return View("Create", cropVM);
            }

            if (User.IsInRole("Employee"))
                await _notifications.NotifyEmployeeChangeAsync("crop", "created", User.Identity?.Name);

            TempData["Success"] = "Crop created successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = _cropService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditCropVM
            {
                CropType = result.Item3.CropType,
                PlantingDate = result.Item3.PlantingDate,
                ExpectedHarvestDate = result.Item3.ExpectedHarvestDate,
                GrowthStage = result.Item3.GrowthStage,
                ImageName = result.Item3.ImageName
            };

            ViewBag.CropId = id;
            return View(editVM);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveEdit(EditCropVM editCrop, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CropId = id;
                return View("Edit", editCrop);
            }

            var existing = _cropService.Details(id);
            if (existing.Item1 == true || existing.Item3 == null)
                return NotFound();
            var hasRecordChanges = existing.Item3.CropType != editCrop.CropType
                || existing.Item3.PlantingDate != editCrop.PlantingDate
                || existing.Item3.ExpectedHarvestDate != editCrop.ExpectedHarvestDate
                || existing.Item3.GrowthStage != editCrop.GrowthStage;

            var result = _cropService.Edit(editCrop, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError(string.Empty, result.Item2 ?? "Error updating crop.");
                ViewBag.CropId = id;
                return View("Edit", editCrop);
            }

            if (User.IsInRole("Employee") && hasRecordChanges)
                await _notifications.NotifyEmployeeChangeAsync("crop", "updated", User.Identity?.Name);

            TempData["Success"] = "Crop updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = _cropService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var deleteVM = new DeleteCropVM
            {
                CropType = result.Item3.CropType,
                PlantingDate = result.Item3.PlantingDate,
                ExpectedHarvestDate = result.Item3.ExpectedHarvestDate,
                GrowthStage = result.Item3.GrowthStage
            };

            ViewBag.CropId = id;
            return View(deleteVM);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDelet(DeleteCropVM deleteCrop, int id)
        {
            var result = _cropService.Delet(deleteCrop, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError(string.Empty, result.Item2 ?? "Error deleting crop.");
                ViewBag.CropId = id;
                return View("Delete", deleteCrop);
            }

            if (User.IsInRole("Employee"))
                await _notifications.NotifyEmployeeChangeAsync("crop", "deleted", User.Identity?.Name);

            TempData["Success"] = "Crop deleted successfully.";
            return RedirectToAction("Index");
        }

        // Fills the Farm dropdown in the Create form
        private void LoadFarmsDropdown()
        {
            var farms = _farmService.GetAll();
            ViewBag.Farms = new SelectList(
                farms.Item3 ?? new List<GetAllFarmVM>(), "ID", "Name");
        }
    }
}
