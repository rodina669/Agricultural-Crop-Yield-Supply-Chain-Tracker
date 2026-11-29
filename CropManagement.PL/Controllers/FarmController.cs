using System.Security.Claims;
using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    // After Identity: [Authorize(Roles = "Maker,Admin")] on the Create/Edit/Delete actions
    public class FarmController : Controller
    {
        private readonly IFarmService farmService;
        private readonly IMakerCheckerService _makerCheckerService;

        // Dependency Injection (registered in Program.cs)
        public FarmController(IFarmService farmService, IMakerCheckerService makerCheckerService)
        {
            this.farmService = farmService;
            _makerCheckerService = makerCheckerService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Maker-User-1";
        private string CurrentUserName => User.Identity?.Name ?? "Maker";

        public IActionResult Index()
        {
            var result = farmService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllFarmVM>());
            }
            return View(result.Item3);
        }

        public IActionResult Details(int id)
        {
            var result = farmService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            return View(result.Item3);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(CreateFarmVM farmVM)
        {
            if (!ModelState.IsValid)
                return View("Create", farmVM);

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Farm", null, ApprovalActionType.Create,
                (CreateFarmVM?)null, farmVM, CurrentUserId, CurrentUserName);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                return View("Create", farmVM);
            }

            TempData["SuccessMessage"] = "Farm creation request sent for approval.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = farmService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditFarmVM
            {
                Name = result.Item3.Name,
                Location = result.Item3.Location,
                Area = result.Item3.Area,
                Owner = result.Item3.Owner
            };

            ViewBag.FarmId = id;
            return View(editVM);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(EditFarmVM editFarm, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FarmId = id;
                return View("Edit", editFarm);
            }

            // old values are shown to the Checker for comparison
            var oldFarm = farmService.Details(id).Item3;

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Farm", id, ApprovalActionType.Update,
                oldFarm, editFarm, CurrentUserId, CurrentUserName);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                ViewBag.FarmId = id;
                return View("Edit", editFarm);
            }

            TempData["SuccessMessage"] = "Farm update request sent for approval.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = farmService.Details(id);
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

        [HttpPost]
        public async Task<IActionResult> SaveDelete(DeleteFarmVM deleteFarm, int id)
        {
            var oldFarm = farmService.Details(id).Item3;

            var (success, message) = await _makerCheckerService.SubmitRequestAsync(
                "Farm", id, ApprovalActionType.Delete,
                oldFarm, (DeleteFarmVM?)null, CurrentUserId, CurrentUserName);

            if (!success)
            {
                ModelState.AddModelError("", message ?? "Error submitting the request");
                ViewBag.FarmId = id;
                return View("Delete", deleteFarm);
            }

            TempData["SuccessMessage"] = "Farm deletion request sent for approval.";
            return RedirectToAction("Index");
        }
    }
}
