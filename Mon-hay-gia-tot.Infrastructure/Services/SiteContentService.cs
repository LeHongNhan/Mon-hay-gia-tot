using Microsoft.EntityFrameworkCore;
using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Domain.Constants;
using Mon_hay_gia_tot.Infrastructure.Persistence;

namespace Mon_hay_gia_tot.Infrastructure.Services;

public class SiteContentService(
    MonHayGiaTotDbContext context,
    ICatalogService catalogService) : ISiteContentService
{
    public async Task<NoiDungGioiThieuDto> LayNoiDungGioiThieuAsync(CancellationToken cancellationToken = default)
    {
        var settings = await context.CaiDatTiems
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Khoa, x => x.GiaTri, cancellationToken);

        return new NoiDungGioiThieuDto(
            settings.GetValueOrDefault(KhoaCaiDat.EmailLienHe, string.Empty),
            settings.GetValueOrDefault(KhoaCaiDat.GioPhanHoi, string.Empty),
            settings.GetValueOrDefault(KhoaCaiDat.DiaChi, string.Empty),
            settings.GetValueOrDefault(KhoaCaiDat.MoTaGioiThieu, string.Empty));
    }

    public async Task<ThongTinChanTrangDto> LayThongTinChanTrangAsync(CancellationToken cancellationToken = default)
    {
        var keHangs = await catalogService.LayDanhSachKeHangAsync(cancellationToken);
        var settings = await context.CaiDatTiems
            .AsNoTracking()
            .Where(x => x.Khoa == KhoaCaiDat.KhauHieu || x.Khoa == KhoaCaiDat.BanQuyen)
            .ToDictionaryAsync(x => x.Khoa, x => x.GiaTri, cancellationToken);

        return new ThongTinChanTrangDto(
            keHangs,
            settings.GetValueOrDefault(KhoaCaiDat.KhauHieu, string.Empty),
            settings.GetValueOrDefault(KhoaCaiDat.BanQuyen, string.Empty));
    }
}
