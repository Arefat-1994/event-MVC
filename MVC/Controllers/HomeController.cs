using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using NuGet.Packaging.Licenses;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["My Name is"] = "Arefat";
            ViewBag.Myfather = "Z.";
            TempData["Title"] = "(student)";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
