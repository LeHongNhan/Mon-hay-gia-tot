namespace Mon_hay_gia_tot.Application.DTOs;

public sealed record KeHangDto(
    int Ma,
    string DuongDan,
    string Ten,
    string HinhAnh,
    string LopMau,
    int SoSanPham);

public sealed record MucGiaDto(
    int Ma,
    string DuongDan,
    string TieuDe,
    string MoTaNgan,
    decimal GiaToiDa,
    string HinhAnh,
    string LopMau);

public sealed record ChuDeDto(
    int Ma,
    string DuongDan,
    string Ten,
    string TenNgan,
    string MoTaNgan,
    string HinhAnh);

public sealed record GocRiengDto(
    int Ma,
    string DuongDan,
    string Ten,
    string MoTaNgan,
    string HinhAnh,
    string LopMau);

public sealed record SanPhamDto(
    int Ma,
    string DuongDan,
    string TenHienThi,
    decimal GiaThamKhao,
    string DuongDanKeHang,
    string TenKeHang,
    string? ChuNhanNoi,
    string? MauNhanNoi,
    string MoTaNgan,
    string MoTaChiTiet,
    string HinhChinh,
    string LienKetTiepThi,
    DateTime NgayCapNhatGia);

public sealed record BaiVietDto(
    int Ma,
    string DuongDan,
    string NhanHienThi,
    string TieuDe,
    string TomTat,
    string HinhChinh,
    string? ChuThayTheHinh);

public sealed record TrangChuDto(
    IReadOnlyList<KeHangDto> KeHangs,
    IReadOnlyList<MucGiaDto> MucGias,
    IReadOnlyList<ChuDeDto> ChuDes,
    IReadOnlyList<GocRiengDto> GocRiengs,
    IReadOnlyList<SanPhamDto> SanPhamNoiBats);

public sealed record BoLocSanPhamDto(
    string? KeHang = null,
    string? MucGia = null,
    string? ChuDe = null,
    string? GocRieng = null,
    string? TuKhoa = null,
    string? SapXep = null);

public sealed record KetQuaDanhSachSanPhamDto(
    string TieuDe,
    IReadOnlyList<SanPhamDto> SanPhams,
    IReadOnlyList<KeHangDto> KeHangs,
    string KeHangDangChon,
    string MucGiaDangChon,
    string ChuDeDangChon,
    string GocRiengDangChon,
    string TuKhoa,
    string SapXep);

public sealed record ChiTietSanPhamDto(
    SanPhamDto SanPham,
    IReadOnlyList<SanPhamDto> SanPhamLienQuan);

public sealed record KetQuaTracNghiemDto(
    IReadOnlyList<ChuDeDto> ChuDes,
    IReadOnlyList<MucGiaDto> MucGias,
    string ChuDeDangChon,
    decimal GiaToiDaDangChon,
    bool DaGui,
    IReadOnlyList<SanPhamDto> KetQuas);

public sealed record ThongTinLienKetClickDto(
    string? TrangNguon,
    string? ViTriNutBam,
    string? NguonTruyCap,
    string? DuongDanTruocKhiBam,
    string? DiaChiIp,
    string? TrinhDuyet);

public sealed record LoiNhanMoiDto(
    string TenKhach,
    string ThuDienTu,
    string NoiDung);

public sealed record NoiDungGioiThieuDto(
    string EmailLienHe,
    string GioPhanHoi,
    string DiaChi,
    string MoTaGioiThieu);

public sealed record ThongTinChanTrangDto(
    IReadOnlyList<KeHangDto> KeHangs,
    string KhauHieu,
    string BanQuyen);

public sealed record KetQuaDongBoGiaDto(
    bool ThanhCong,
    int SoSanPhamDaCapNhat,
    string ThongBao);
