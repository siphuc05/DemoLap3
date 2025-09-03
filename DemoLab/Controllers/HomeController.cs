using System.Diagnostics;
using DemoLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoLab.Controllers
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
            var product = new List<Product>
            {
                new Product { Id=1, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/Image/Producs/b4.jpg"},
                new Product { Id=2, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/Image/Producs/b4.jpg"},
                new Product { Id=3, Name="Nồi cơm điện cao tần Nagakawa NAG0102", Image="/Image/Producs/b4.jpg"}
            };
            return View(product);
        }

        public IActionResult Privacy()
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
