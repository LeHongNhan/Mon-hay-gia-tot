using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;

namespace Mon_hay_gia_tot.Controllers;

public class GoController(IClickTrackingService clickTrackingService) : Controller
{
    [HttpGet("/go/{slug}")]
    public async Task<IActionResult> Index(
        string slug,
        [FromQuery] string? source,
        [FromQuery] string? position,
        CancellationToken cancellationToken)
    {
        var thongTin = new ThongTinLienKetClickDto(
            TrangNguon: source,
            ViTriNutBam: position,
            NguonTruyCap: "Website",
            DuongDanTruocKhiBam: Request.Headers.Referer.ToString(),
            DiaChiIp: HttpContext.Connection.RemoteIpAddress?.ToString(),
            TrinhDuyet: Request.Headers.UserAgent.ToString());

        var targetUrl = await clickTrackingService.GhiLuotBamVaLayLienKetAsync(
            slug,
            thongTin,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(targetUrl))
            return NotFound();

        return Redirect(targetUrl);
    }
}
