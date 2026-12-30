using Microsoft.AspNetCore.Mvc;

namespace Mon_hay_gia_tot.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index() => View();

        [HttpGet("/gioi-thieu")]
        public IActionResult About() => View();
    }
}
