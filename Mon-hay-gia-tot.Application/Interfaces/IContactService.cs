using Mon_hay_gia_tot.Application.DTOs;

namespace Mon_hay_gia_tot.Application.Interfaces;

public interface IContactService
{
    Task LuuLoiNhanAsync(LoiNhanMoiDto loiNhan, CancellationToken cancellationToken = default);
}
