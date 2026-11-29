using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    public class DistributionsController : Controller
    {
        private readonly IDistributionService _service;

        public DistributionsController(IDistributionService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
            => View(await _service.GetAllAsync());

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
                if (success) return RedirectToAction(nameof(Index));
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
                var (success, error) = await _service.UpdateAsync(vm);
                if (success) return RedirectToAction(nameof(Index));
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
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task FillListsAsync(DistributionVM vm)
        {
            vm.Harvests = await _service.GetHarvestOptionsAsync();
            vm.Distributors = await _service.GetDistributorOptionsAsync();
        }
    }
}
