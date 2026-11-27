using CropManagement.BLL.ModelVM.Crops;
using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.BLL.Service.Impelementation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    public class CropController : Controller
    {
        private readonly ICropService cropService = new CropService();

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
        public IActionResult SaveData(CreatCropVM cropVM)
        {
            if (!ModelState.IsValid)
            {
                LoadFarmsDropdown();
                return View("Create", cropVM);
            }

            var result = cropService.Creat(cropVM);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error creating crop");
                LoadFarmsDropdown();
                return View("Create", cropVM);
            }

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
        public IActionResult SaveEdit(EditCropVM editCrop, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CropId = id;
                return View("Edit", editCrop);
            }

            var result = cropService.Edit(editCrop, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error updating crop");
                ViewBag.CropId = id;
                return View("Edit", editCrop);
            }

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
        public IActionResult SaveDelet(DeleteCropVM deleteCrop, int id)
        {
            var result = cropService.Delet(deleteCrop, id);

            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error deleting crop");
                ViewBag.CropId = id;
                return View("Delete", deleteCrop);
            }

            return RedirectToAction("Index");
        }

        // Fills the Farm dropdown in the Create form
        private void LoadFarmsDropdown()
        {
            var farms = new FarmService().GetAll();
            ViewBag.Farms = new SelectList(
                farms.Item3 ?? new List<GetAllFarmVM>(), "ID", "Name");
        }
    }
}
