using CropManagement.BLL.Service.Abstraction;
using CropManagement.BLL.Service.Impelementation;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService service = new DashboardService();

        public IActionResult Index()
        {
            var model = service.GetDashboard();
            return View(model);
        }
    }
}
