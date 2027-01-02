using Mon_hay_gia_tot.Application.DTOs;

namespace Mon_hay_gia_tot.Application.Interfaces;

public interface IQuizService
{
    Task<KetQuaTracNghiemDto> LayTrangTracNghiemAsync(
        string? duongDanChuDe,
        decimal? giaToiDa,
        CancellationToken cancellationToken = default);
}
