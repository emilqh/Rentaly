using System.Diagnostics;
using Lab14.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab14.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
