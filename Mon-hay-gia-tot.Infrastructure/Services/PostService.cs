using Microsoft.EntityFrameworkCore;
using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Domain.Constants;
using Mon_hay_gia_tot.Infrastructure.Persistence;

namespace Mon_hay_gia_tot.Infrastructure.Services;

public class PostService(MonHayGiaTotDbContext context) : IPostService
{
    public async Task<IReadOnlyList<BaiVietDto>> LayDanhSachBaiVietDaDangAsync(CancellationToken cancellationToken = default)
    {
        return await context.BaiViets
            .AsNoTracking()
            .Where(b => b.TrangThai == TrangThaiBaiViet.DaDang)
            .OrderBy(b => b.ThuTuHienThi)
            .ThenByDescending(b => b.NgayDang)
            .Select(b => new BaiVietDto(
                b.Ma,
                b.DuongDan,
                b.NhanHienThi,
                b.TieuDe,
                b.TomTat,
                b.HinhChinh,
                b.ChuThayTheHinh))
            .ToListAsync(cancellationToken);
    }
}
