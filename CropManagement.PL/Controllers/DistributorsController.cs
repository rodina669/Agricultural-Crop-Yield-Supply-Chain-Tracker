using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    public class DistributorsController : Controller
    {
        private readonly IDistributorService _service;

        public DistributorsController(IDistributorService service)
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

        public IActionResult Create() => View(new DistributorVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DistributorVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _service.CreateAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var vm = await _service.GetByIdAsync(id.Value);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DistributorVM vm)
        {
            if (id != vm.Id) return NotFound();
            if (!ModelState.IsValid) return View(vm);

            var ok = await _service.UpdateAsync(vm);
            if (!ok) return NotFound();
            return RedirectToAction(nameof(Index));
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
            var (success, error) = await _service.DeleteAsync(id);
            if (!success)
            {
                ModelState.AddModelError("", error!);
                var vm = await _service.GetDetailsAsync(id);
                if (vm == null) return NotFound();
                return View("Delete", vm);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}