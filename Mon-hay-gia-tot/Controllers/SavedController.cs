using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers;

public class SavedController(ICatalogService catalogService) : Controller
{
    [HttpGet("/mon-da-luu")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var products = await catalogService.LayTatCaSanPhamHienThiAsync(cancellationToken);
        var model = products.Select(p => p.ToViewModel()).ToList();

        ViewData["ActivePage"] = "saved";
        return View(model);
    }
}
