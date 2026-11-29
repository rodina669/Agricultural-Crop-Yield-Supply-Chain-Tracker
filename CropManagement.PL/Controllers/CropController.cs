using System.Security.Claims;
using CropManagement.BLL.ModelVM.Crops;
using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    public class CropController : Controller
    {
        private readonly ICropService cropService;
        private readonly IFarmService farmService;
        private readonly IMakerCheckerService _makerCheckerService;

        // Dependency Injection (registered in Program.cs)
        public CropController(ICropService cropService, IFarmService farmService, IMakerCheckerService makerCheckerService)
        {
            this.cropService = cropService;
            this.farmService = farmService;
            _makerCheckerService = makerCheckerService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Maker-User-1";
        private string CurrentUserName => User.Identity?.Name ?? "Maker";

        public IActionResult Index()
        {
            var result = cropService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllCropVM>());
            }
            return View(result.Item3);
        }

        public IActionResult Details(int id)
        {
            var result = cropService.Details(id);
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

        [HttpPost]
        public async Task<IActionResult> SaveData(CreatCropVM cropVM)
        {
            if (!ModelState.IsValid)
            {
                LoadFarmsDropdown();
                return View("Create", cropVM);
            }

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Crop", null, ApprovalActionType.Create,
                (CreatCropVM?)null, cropVM, CurrentUserId, CurrentUserName);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                LoadFarmsDropdown();
                return View("Create", cropVM);
            }

            TempData["SuccessMessage"] = "Crop creation request sent for approval.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = cropService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditCropVM
            {
                CropType = result.Item3.CropType,
                PlantingDate = result.Item3.PlantingDate,
                ExpectedHarvestDate = result.Item3.ExpectedHarvestDate,
                GrowthStage = result.Item3.GrowthStage
            };

            ViewBag.CropId = id;
            return View(editVM);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(EditCropVM editCrop, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CropId = id;
                return View("Edit", editCrop);
            }

            var oldCrop = cropService.Details(id).Item3;

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Crop", id, ApprovalActionType.Update,
                oldCrop, editCrop, CurrentUserId, CurrentUserName);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                ViewBag.CropId = id;
                return View("Edit", editCrop);
            }

            TempData["SuccessMessage"] = "Crop update request sent for approval.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = cropService.Details(id);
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

        [HttpPost]
        public async Task<IActionResult> SaveDelet(DeleteCropVM deleteCrop, int id)
        {
            var oldCrop = cropService.Details(id).Item3;

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Crop", id, ApprovalActionType.Delete,
                oldCrop, (DeleteCropVM?)null, CurrentUserId, CurrentUserName);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                ViewBag.CropId = id;
                return View("Delete", deleteCrop);
            }

            TempData["SuccessMessage"] = "Crop deletion request sent for approval.";
            return RedirectToAction("Index");
        }

        // Fills the Farm dropdown in the Create form
        private void LoadFarmsDropdown()
        {
            var farms = farmService.GetAll();
            ViewBag.Farms = new SelectList(
                farms.Item3 ?? new List<GetAllFarmVM>(), "ID", "Name");
        }
    }
}
