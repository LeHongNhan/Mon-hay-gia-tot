using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.ViewComponents;

public class HeaderMenuViewComponent(ICatalogService catalogService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(string activePage, string searchQuery)
    {
        var categories = await catalogService.LayDanhSachKeHangAsync(HttpContext.RequestAborted);
        var model = new HeaderMenuViewModel
        {
            ActivePage = activePage,
            SearchQuery = searchQuery,
            Categories = categories.Select(c => c.ToViewModel()).ToList()
        };

        return View(model);
    }
}
