using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Domain.Constants;
using Mon_hay_gia_tot.Domain.Entities;
using Mon_hay_gia_tot.Infrastructure.Persistence;

namespace Mon_hay_gia_tot.Infrastructure.Services;

public class ContactService(MonHayGiaTotDbContext context) : IContactService
{
    public async Task LuuLoiNhanAsync(LoiNhanMoiDto loiNhan, CancellationToken cancellationToken = default)
    {
        var entity = new LoiNhan
        {
            TenKhach = loiNhan.TenKhach.Trim(),
            ThuDienTu = loiNhan.ThuDienTu.Trim(),
            NoiDung = loiNhan.NoiDung.Trim(),
            TrangThai = TrangThaiLoiNhan.Moi,
            NgayGui = DateTime.UtcNow
        };

        context.LoiNhans.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}
