using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TraceabilityController : Controller
    {
        private readonly ITraceabilityService _service;

        public TraceabilityController(ITraceabilityService service)
        {
            _service = service;
        }


        public async Task<IActionResult> Index(int? harvestId)
        {
            var vm = await _service.GetAsync(harvestId);
            return View(vm);
        }
    }
}
