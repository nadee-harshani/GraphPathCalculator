using Microsoft.AspNetCore.Mvc;

namespace GraphPathCalculator.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public ActionResult Index()
        {
            ViewBag.Nodes = new[] { "A", "B", "C", "D", "E", "F", "G" };
            return View();
        }
    }
}
