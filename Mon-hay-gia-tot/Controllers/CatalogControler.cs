using Microsoft.AspNetCore.Mvc;

namespace Mon_hay_gia_tot.Controllers
{
    public class CatalogControler : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
