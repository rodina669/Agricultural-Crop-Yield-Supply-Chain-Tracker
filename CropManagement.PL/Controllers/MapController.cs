using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    public class MapController : Controller
    {
        private readonly IMapService _service;

        public MapController(IMapService service)
        {
            _service = service;
        }

        public IActionResult Index() => View();

       
        public async Task<IActionResult> GetMarkers()
            => Json(await _service.GetMarkersAsync());

        public async Task<IActionResult> GetLines()
     => Json(await _service.GetLinesAsync());
    }
}
