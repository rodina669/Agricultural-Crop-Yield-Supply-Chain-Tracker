using System.Security.Claims;
using System.Text;
using CropManagement.BLL;
using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class FarmController : Controller
    {
        private readonly IFarmService _farmService;
        private readonly IMakerCheckerService _makerCheckerService;
        private readonly CropManagementDbContext _db;

        public FarmController(IFarmService farmService, IMakerCheckerService makerCheckerService, CropManagementDbContext db)
        {
            _farmService = farmService;
            _makerCheckerService = makerCheckerService;
            _db = db;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The authenticated user has no identifier.");

        private const int PageSize = 8;

        public IActionResult Index(string? q, int page = 1, string view = "cards")
        {
            var result = _farmService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllFarmVM>());
            }

            var all = result.Item3 ?? new List<GetAllFarmVM>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(f =>
                    f.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    f.Location.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    f.Owner.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var total = all.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.Q = q;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total = total;
            ViewBag.View = view == "table" ? "table" : "cards";
            ViewBag.TotalArea = all.Sum(f => f.Area);
            ViewBag.OwnerCount = all.Select(f => f.Owner).Distinct().Count();
            ViewBag.LocationCount = all.Select(f => f.Location).Distinct().Count();
            ViewBag.CropTotal = _db.Crops.Count(c => c.IsDelete != true);
            ViewBag.CropCounts = _db.Crops
                .Where(c => c.IsDelete != true)
                .GroupBy(c => c.FarmId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionary(x => x.Key, x => x.Count);
            return View(all.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        [HttpGet]
        public IActionResult ExportCsv(string? q)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var result = _farmService.GetAll();
            var all = result.Item3 ?? new List<GetAllFarmVM>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                all = all.Where(f =>
                    f.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    f.Location.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    f.Owner.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var csv = new StringBuilder();
            csv.AppendLine("Id,Name,Location,Area,Owner");
            foreach (var f in all)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    f.ID.ToString(),
                    Csv(f.Name), Csv(f.Location), f.Area.ToString("0.##"), Csv(f.Owner)
                }));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "farms.csv");
        }

        private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

        public IActionResult Details(int id)
        {
            var result = _farmService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            ViewBag.Crops = _db.Crops
                .Where(c => c.FarmId == id && c.IsDelete != true)
                .OrderBy(c => c.CropType)
                .Select(c => new { c.ID, CropType = c.CropType.ToString(), GrowthStage = c.GrowthStage.ToString() })
                .ToList();

            return View(result.Item3);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(CreateFarmVM farmVM)
        {
            if (!ModelState.IsValid)
                return View("Create", farmVM);

            if (User.IsInRole("Admin"))
            {
                var result = _farmService.Creat(farmVM);
                if (result.Item1 == true)
                {
                    ModelState.AddModelError(string.Empty, result.Item2 ?? "Could not create farm.");
                    return View("Create", farmVM);
                }

                TempData["Success"] = "Farm created successfully.";
                return RedirectToAction(nameof(Index));
            }

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Farm", null, ApprovalActionType.Create,
                (CreateFarmVM?)null, farmVM, CurrentUserId,
                User.Identity?.Name);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                return View("Create", farmVM);
            }

            TempData["Success"] = "Farm creation request sent for approval.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = _farmService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditFarmVM
            {
                Name = result.Item3.Name,
                Location = result.Item3.Location,
                Area = result.Item3.Area,
                Owner = result.Item3.Owner,
                ImageName = result.Item3.ImageName,
                Latitude = result.Item3.Latitude,
                Longitude = result.Item3.Longitude
            };

            ViewBag.FarmId = id;
            return View(editVM);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveEdit(EditFarmVM editFarm, int id)
        {
            if (!RecordImageCatalog.IsAllowed("Farm", editFarm.ImageName))
                ModelState.AddModelError(nameof(editFarm.ImageName), "Choose a farm image from the available options.");
            if (!ModelState.IsValid)
            {
                ViewBag.FarmId = id;
                return View("Edit", editFarm);
            }

            var farmResult = _farmService.Details(id);
            if (farmResult.Item1 == true || farmResult.Item3 == null)
                return NotFound();

            var oldFarm = farmResult.Item3;
            var hasFarmDataChanges = oldFarm.Name != editFarm.Name
                || oldFarm.Location != editFarm.Location
                || oldFarm.Area != editFarm.Area
                || oldFarm.Owner != editFarm.Owner
                || oldFarm.Latitude != editFarm.Latitude
                || oldFarm.Longitude != editFarm.Longitude;

            if (!hasFarmDataChanges)
            {
                if (oldFarm.ImageName != editFarm.ImageName)
                {
                    var imageResult = _farmService.Edit(editFarm, id);
                    if (imageResult.Item1 == true)
                    {
                        ModelState.AddModelError(string.Empty, imageResult.Item2 ?? "Could not update the farm photo.");
                        ViewBag.FarmId = id;
                        return View("Edit", editFarm);
                    }

                    TempData["Success"] = "Farm photo updated successfully.";
                }
                else
                {
                    TempData["Success"] = "No changes were made to the farm.";
                }
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                var result = _farmService.Edit(editFarm, id);
                if (result.Item1 == true)
                {
                    ModelState.AddModelError(string.Empty, result.Item2 ?? "Could not update farm.");
                    ViewBag.FarmId = id;
                    return View("Edit", editFarm);
                }

                TempData["Success"] = "Farm updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            if (oldFarm.ImageName != editFarm.ImageName)
            {
                var imageOnlyUpdate = new EditFarmVM
                {
                    Name = oldFarm.Name,
                    Location = oldFarm.Location,
                    Area = oldFarm.Area,
                    Owner = oldFarm.Owner,
                    ImageName = editFarm.ImageName,
                    Latitude = oldFarm.Latitude,
                    Longitude = oldFarm.Longitude
                };
                var imageResult = _farmService.Edit(imageOnlyUpdate, id);
                if (imageResult.Item1 == true)
                {
                    ModelState.AddModelError(string.Empty, imageResult.Item2 ?? "Could not update the farm photo.");
                    ViewBag.FarmId = id;
                    return View("Edit", editFarm);
                }
            }

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Farm", id, ApprovalActionType.Update,
                oldFarm, editFarm, CurrentUserId,
                User.Identity?.Name);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message ?? "Error submitting the request.");
                ViewBag.FarmId = id;
                return View("Edit", editFarm);
            }

            TempData["Success"] = "Farm update request sent for approval.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = _farmService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var deleteVM = new DeleteFarmVM
            {
                Name = result.Item3.Name,
                Location = result.Item3.Location,
                Area = result.Item3.Area,
                Owner = result.Item3.Owner
            };

            ViewBag.FarmId = id;
            return View(deleteVM);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDelete(DeleteFarmVM deleteFarm, int id)
        {
            var farmResult = _farmService.Details(id);
            if (farmResult.Item1 == true || farmResult.Item3 == null)
                return NotFound();

            if (User.IsInRole("Admin"))
            {
                var result = _farmService.Delet(deleteFarm, id);
                if (result.Item1 == true)
                {
                    ModelState.AddModelError(string.Empty, result.Item2 ?? "Could not delete farm.");
                    ViewBag.FarmId = id;
                    return View("Delete", deleteFarm);
                }

                TempData["Success"] = "Farm deleted successfully.";
                return RedirectToAction(nameof(Index));
            }

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Farm", id, ApprovalActionType.Delete,
                farmResult.Item3, (DeleteFarmVM?)null,
                CurrentUserId,
                User.Identity?.Name);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                ViewBag.FarmId = id;
                return View("Delete", deleteFarm);
            }

            TempData["Success"] = "Farm deletion request sent for approval.";
            return RedirectToAction("Index");
        }
    }
}
