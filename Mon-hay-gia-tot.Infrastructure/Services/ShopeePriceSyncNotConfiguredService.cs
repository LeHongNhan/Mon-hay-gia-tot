using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;

namespace Mon_hay_gia_tot.Infrastructure.Services;

public class ShopeePriceSyncNotConfiguredService : IDongBoGiaShopeeService
{
    public Task<KetQuaDongBoGiaDto> DongBoGiaAsync(CancellationToken cancellationToken = default)
    {
        var result = new KetQuaDongBoGiaDto(
            ThanhCong: false,
            SoSanPhamDaCapNhat: 0,
            ThongBao: "Chưa cấu hình quyền truy cập Shopee Affiliate API. Hệ thống không cào dữ liệu từ trang Shopee.");

        return Task.FromResult(result);
    }
}
