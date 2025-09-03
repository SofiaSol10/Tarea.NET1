using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tarea1_ejercicio1.Models;

namespace Tarea1_ejercicio1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Acción para mostrar las listas
        public IActionResult Listas()
        {
            return View();
        }
        // Acción para mostrar la tabla
        public IActionResult Tabla()
        {
            return View();
        }

        // Acción para mostrar el supermercado (Ejercicio 3)
        public IActionResult Supermercado()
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
