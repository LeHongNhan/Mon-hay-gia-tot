using Mon_hay_gia_tot.Application.DTOs;

namespace Mon_hay_gia_tot.Application.Interfaces;

public interface IClickTrackingService
{
    Task<string?> GhiLuotBamVaLayLienKetAsync(
        string duongDanSanPham,
        ThongTinLienKetClickDto thongTin,
        CancellationToken cancellationToken = default);
}
