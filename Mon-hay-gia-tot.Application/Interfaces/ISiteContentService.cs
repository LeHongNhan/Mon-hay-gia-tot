using Mon_hay_gia_tot.Application.DTOs;

namespace Mon_hay_gia_tot.Application.Interfaces;

public interface ISiteContentService
{
    Task<NoiDungGioiThieuDto> LayNoiDungGioiThieuAsync(CancellationToken cancellationToken = default);
    Task<ThongTinChanTrangDto> LayThongTinChanTrangAsync(CancellationToken cancellationToken = default);
}
