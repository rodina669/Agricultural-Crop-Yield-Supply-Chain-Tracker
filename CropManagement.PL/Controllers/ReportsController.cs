using CropManagement.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IReportsService _service;
        public ReportsController(IReportsService service) { _service = service; }

        public IActionResult Index(int? farmId, int? year)
            => View(_service.GetReport(farmId, year));
    }
}
