using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Domain.Constants;

namespace Mon_hay_gia_tot.Models;

public static class ViewModelMapper
{
    public static CategoryViewModel ToViewModel(this KeHangDto dto) => new()
    {
        Slug = dto.DuongDan,
        Name = dto.Ten,
        Image = dto.HinhAnh,
        TileClass = dto.LopMau,
        ProductCount = dto.SoSanPham
    };

    public static BudgetViewModel ToViewModel(this MucGiaDto dto) => new()
    {
        Slug = dto.DuongDan,
        Title = dto.TieuDe,
        Subtitle = dto.MoTaNgan,
        MaxPrice = dto.GiaToiDa,
        Image = dto.HinhAnh,
        CardClass = dto.LopMau
    };

    public static ThemeViewModel ToViewModel(this ChuDeDto dto) => new()
    {
        Slug = dto.DuongDan,
        Name = dto.Ten,
        ShortName = dto.TenNgan,
        Subtitle = dto.MoTaNgan,
        Image = dto.HinhAnh
    };

    public static CollectionViewModel ToViewModel(this GocRiengDto dto) => new()
    {
        Slug = dto.DuongDan,
        Name = dto.Ten,
        Subtitle = dto.MoTaNgan,
        Image = dto.HinhAnh,
        CardClass = dto.LopMau
    };

    public static ProductViewModel ToViewModel(this SanPhamDto dto) => new()
    {
        Id = dto.DuongDan,
        Name = dto.TenHienThi,
        Price = dto.GiaThamKhao,
        Category = dto.DuongDanKeHang,
        CategoryLabel = dto.TenKeHang,
        Highlight = dto.ChuNhanNoi ?? string.Empty,
        BadgeTone = MapBadgeTone(dto.MauNhanNoi),
        Note = dto.MoTaNgan,
        Image = dto.HinhChinh,
        Detail = dto.MoTaChiTiet
    };

    public static PostViewModel ToViewModel(this BaiVietDto dto) => new()
    {
        Slug = dto.DuongDan,
        Tag = dto.NhanHienThi,
        Title = dto.TieuDe,
        Excerpt = dto.TomTat,
        Image = dto.HinhChinh,
        ImageAlt = string.IsNullOrWhiteSpace(dto.ChuThayTheHinh) ? dto.TieuDe : dto.ChuThayTheHinh
    };

    private static string MapBadgeTone(string? mauNhanNoi) => mauNhanNoi switch
    {
        MauNhanNoi.Xanh => "bg-[#4c8c4a] text-white",
        MauNhanNoi.Cam => "bg-[#e66f22] text-white",
        MauNhanNoi.Tim => "bg-[#7c5cbf] text-white",
        _ => string.Empty
    };
}
