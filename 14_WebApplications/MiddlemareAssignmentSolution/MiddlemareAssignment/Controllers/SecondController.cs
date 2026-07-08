using Microsoft.AspNetCore.Mvc;

namespace MiddlemareAssignment.Controllers
{
    public class SecondController : Controller
    {
        public IActionResult Index1() => View();
        public IActionResult Index2() => View();
        public IActionResult Index3() => View();
    }
}