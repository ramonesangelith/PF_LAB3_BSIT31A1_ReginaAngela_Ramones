using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RamonesAutoMobs.Models;

namespace RamonesAutoMobs.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
