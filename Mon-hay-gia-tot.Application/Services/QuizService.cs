using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;

namespace Mon_hay_gia_tot.Application.Services;

public class QuizService(ICatalogService catalogService) : IQuizService
{
    public async Task<KetQuaTracNghiemDto> LayTrangTracNghiemAsync(
        string? duongDanChuDe,
        decimal? giaToiDa,
        CancellationToken cancellationToken = default)
    {
        var chuDes = await catalogService.LayDanhSachChuDeAsync(cancellationToken);
        var mucGias = await catalogService.LayDanhSachMucGiaAsync(cancellationToken);

        var daGui = !string.IsNullOrWhiteSpace(duongDanChuDe) && giaToiDa.HasValue && giaToiDa.Value > 0;
        var chuDeMacDinh = chuDes.FirstOrDefault()?.DuongDan ?? string.Empty;
        var chuDeDangChon = string.IsNullOrWhiteSpace(duongDanChuDe) ? chuDeMacDinh : duongDanChuDe.Trim();

        // Giá trị mặc định chọn mức thứ 3 (Dưới 200K) nếu có, hoặc mức cuối cùng trong cấu hình DB
        var giaMacDinh = mucGias.Count >= 3
            ? mucGias[2].GiaToiDa
            : mucGias.LastOrDefault()?.GiaToiDa ?? 0;

        var giaToiDaDangChon = giaToiDa.HasValue && giaToiDa.Value > 0 ? giaToiDa.Value : giaMacDinh;

        IReadOnlyList<SanPhamDto> ketQuas = [];
        if (daGui)
        {
            ketQuas = await catalogService.LaySanPhamGoiYTheoChuDeVaGiaAsync(
                chuDeDangChon,
                giaToiDaDangChon,
                cancellationToken);
        }

        return new KetQuaTracNghiemDto(
            chuDes,
            mucGias,
            chuDeDangChon,
            giaToiDaDangChon,
            daGui,
            ketQuas);
    }
}
