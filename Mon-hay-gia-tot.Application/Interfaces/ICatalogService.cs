using Mon_hay_gia_tot.Application.DTOs;

namespace Mon_hay_gia_tot.Application.Interfaces;

public interface ICatalogService
{
    Task<TrangChuDto> LayDuLieuTrangChuAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KeHangDto>> LayDanhSachKeHangAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ChuDeDto>> LayDanhSachChuDeAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MucGiaDto>> LayDanhSachMucGiaAsync(CancellationToken cancellationToken = default);
    Task<KetQuaDanhSachSanPhamDto> TimSanPhamAsync(BoLocSanPhamDto boLoc, CancellationToken cancellationToken = default);
    Task<ChiTietSanPhamDto?> LayChiTietSanPhamAsync(string duongDan, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SanPhamDto>> LayTatCaSanPhamHienThiAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SanPhamDto>> LaySanPhamGoiYTheoChuDeVaGiaAsync(
        string duongDanChuDe,
        decimal giaToiDa,
        CancellationToken cancellationToken = default);
}
