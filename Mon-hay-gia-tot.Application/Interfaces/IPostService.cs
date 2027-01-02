using Mon_hay_gia_tot.Application.DTOs;

namespace Mon_hay_gia_tot.Application.Interfaces;

public interface IPostService
{
    Task<IReadOnlyList<BaiVietDto>> LayDanhSachBaiVietDaDangAsync(CancellationToken cancellationToken = default);
}
