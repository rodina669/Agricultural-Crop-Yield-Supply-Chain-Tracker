using System.Diagnostics;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.PL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class HomeController : Controller
    {
        private readonly IHomeService service;
        public HomeController(IHomeService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return View(service.GetHome());
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        // Friendly 404 / status pages (wired with UseStatusCodePagesWithReExecute in Program.cs)
        [AllowAnonymous]
        public IActionResult HttpStatus(int id)
        {
            Response.StatusCode = id;
            ViewBag.Code = id;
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
