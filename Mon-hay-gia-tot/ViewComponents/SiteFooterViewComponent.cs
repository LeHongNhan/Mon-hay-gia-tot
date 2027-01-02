using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.ViewComponents;

public class SiteFooterViewComponent(ISiteContentService siteContentService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var footer = await siteContentService.LayThongTinChanTrangAsync(HttpContext.RequestAborted);
        var model = new FooterViewModel
        {
            Categories = footer.KeHangs.Select(c => c.ToViewModel()).ToList(),
            Tagline = footer.KhauHieu,
            Copyright = footer.BanQuyen
        };

        return View(model);
    }
}
