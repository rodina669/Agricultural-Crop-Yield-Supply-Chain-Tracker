using System.Diagnostics;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService service;
        public HomeController(IHomeService service) { this.service = service; }

        public IActionResult Index()
        {
            return View(service.GetHome());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Microsoft.AspNetCore.Authorization.AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
