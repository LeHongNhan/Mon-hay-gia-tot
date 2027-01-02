using Mon_hay_gia_tot.Application.DTOs;

namespace Mon_hay_gia_tot.Application.Interfaces;

public interface IDongBoGiaShopeeService
{
    Task<KetQuaDongBoGiaDto> DongBoGiaAsync(CancellationToken cancellationToken = default);
}
