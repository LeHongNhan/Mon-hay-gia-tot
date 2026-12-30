using Microsoft.AspNetCore.Mvc;

namespace Mon_hay_gia_tot.Controllers
{
    public class GoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
