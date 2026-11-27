using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.BLL.Service.Impelementation;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    public class FarmController : Controller
    {
        private readonly IFarmService farmService = new FarmService();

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
        public IActionResult SaveData(CreateFarmVM farmVM)
        {
            if (!ModelState.IsValid)
                return View("Create", farmVM);

            var result = farmService.Creat(farmVM);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error creating farm");
                return View("Create", farmVM);
            }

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
        public IActionResult SaveEdit(EditFarmVM editFarm, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FarmId = id;
                return View("Edit", editFarm);
            }

            var result = farmService.Edit(editFarm, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error updating farm");
                ViewBag.FarmId = id;
                return View("Edit", editFarm);
            }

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
        public IActionResult SaveDelete(DeleteFarmVM deleteFarm, int id)
        {
            var result = farmService.Delet(deleteFarm, id);

            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error deleting farm");
                ViewBag.FarmId = id;
                return View("Delete", deleteFarm);
            }

            return RedirectToAction("Index");
        }
    }
}
