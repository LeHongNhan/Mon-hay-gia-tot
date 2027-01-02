using Microsoft.EntityFrameworkCore;
using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Domain.Constants;
using Mon_hay_gia_tot.Domain.Entities;
using Mon_hay_gia_tot.Infrastructure.Persistence;

namespace Mon_hay_gia_tot.Infrastructure.Services;

public class CatalogService(MonHayGiaTotDbContext context) : ICatalogService
{
    public async Task<TrangChuDto> LayDuLieuTrangChuAsync(CancellationToken cancellationToken = default)
    {
        var keHangs = await LayDanhSachKeHangAsync(cancellationToken);
        var mucGias = await LayDanhSachMucGiaAsync(cancellationToken);
        var chuDes = await LayDanhSachChuDeAsync(cancellationToken);

        var gocRiengs = await context.GocRiengs
            .AsNoTracking()
            .Where(g => g.DangHienThi)
            .OrderBy(g => g.ThuTuHienThi)
            .Select(g => new GocRiengDto(
                g.Ma,
                g.DuongDan,
                g.Ten,
                g.MoTaNgan ?? string.Empty,
                g.HinhAnh ?? string.Empty,
                g.LopMau ?? string.Empty))
            .ToListAsync(cancellationToken);

        var sanPhamNoiBats = await ProjectSanPham(
                context.SanPhams
                    .AsNoTracking()
                    .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi && s.LaMonNoiBat && s.KeHang.DangHienThi)
                    .OrderBy(s => s.ThuTuNoiBat ?? int.MaxValue)
                    .ThenBy(s => s.ThuTuHienThi)
                    .Take(4))
            .ToListAsync(cancellationToken);

        return new TrangChuDto(keHangs, mucGias, chuDes, gocRiengs, sanPhamNoiBats);
    }

    public async Task<IReadOnlyList<KeHangDto>> LayDanhSachKeHangAsync(CancellationToken cancellationToken = default)
    {
        return await context.KeHangs
            .AsNoTracking()
            .Where(k => k.DangHienThi)
            .OrderBy(k => k.ThuTuHienThi)
            .Select(k => new KeHangDto(
                k.Ma,
                k.DuongDan,
                k.Ten,
                k.HinhAnh,
                k.LopMau,
                k.SanPhams.Count(s => s.TrangThai == TrangThaiSanPham.DangHienThi)))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ChuDeDto>> LayDanhSachChuDeAsync(CancellationToken cancellationToken = default)
    {
        return await context.ChuDes
            .AsNoTracking()
            .Where(c => c.DangHienThi)
            .OrderBy(c => c.ThuTuHienThi)
            .Select(c => new ChuDeDto(
                c.Ma,
                c.DuongDan,
                c.Ten,
                string.IsNullOrWhiteSpace(c.TenNgan) ? c.Ten : c.TenNgan,
                c.MoTaNgan ?? string.Empty,
                c.HinhAnh ?? string.Empty))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MucGiaDto>> LayDanhSachMucGiaAsync(CancellationToken cancellationToken = default)
    {
        return await context.MucGias
            .AsNoTracking()
            .Where(m => m.DangHienThi)
            .OrderBy(m => m.ThuTuHienThi)
            .Select(m => new MucGiaDto(
                m.Ma,
                m.DuongDan,
                m.TieuDe,
                m.MoTaNgan ?? string.Empty,
                m.GiaToiDa,
                m.HinhAnh ?? string.Empty,
                m.LopMau ?? string.Empty))
            .ToListAsync(cancellationToken);
    }

    public async Task<KetQuaDanhSachSanPhamDto> TimSanPhamAsync(
        BoLocSanPhamDto boLoc,
        CancellationToken cancellationToken = default)
    {
        var keHangDangChon = string.IsNullOrWhiteSpace(boLoc.KeHang) ? "all" : boLoc.KeHang.Trim();
        var mucGiaDangChon = boLoc.MucGia?.Trim() ?? string.Empty;
        var chuDeDangChon = boLoc.ChuDe?.Trim() ?? string.Empty;
        var gocRiengDangChon = boLoc.GocRieng?.Trim() ?? string.Empty;
        var tuKhoa = boLoc.TuKhoa?.Trim() ?? string.Empty;
        var sapXep = boLoc.SapXep?.Trim().ToLowerInvariant() switch
        {
            "asc" => "asc",
            "desc" => "desc",
            _ => "default"
        };

        var keHangs = await LayDanhSachKeHangAsync(cancellationToken);

        IQueryable<SanPham> query = context.SanPhams
            .AsNoTracking()
            .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi && s.KeHang.DangHienThi);

        string? tieuDeBoLoc = null;

        if (!keHangDangChon.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            var ke = keHangs.FirstOrDefault(k => k.DuongDan.Equals(keHangDangChon, StringComparison.OrdinalIgnoreCase));
            query = query.Where(s => s.KeHang.DuongDan == keHangDangChon);
            tieuDeBoLoc = ke?.Ten;
        }

        if (!string.IsNullOrEmpty(mucGiaDangChon))
        {
            var mucGia = await context.MucGias
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.DangHienThi && m.DuongDan == mucGiaDangChon, cancellationToken);

            if (mucGia is not null)
            {
                query = query.Where(s => s.GiaThamKhao <= mucGia.GiaToiDa);
                tieuDeBoLoc = mucGia.TieuDe;
            }
            else
            {
                query = query.Where(_ => false);
            }
        }

        if (!string.IsNullOrEmpty(chuDeDangChon))
        {
            var chuDe = await context.ChuDes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.DangHienThi && c.DuongDan == chuDeDangChon, cancellationToken);

            if (chuDe is not null)
            {
                query = query.Where(s => s.SanPhamChuDes.Any(sc => sc.MaChuDe == chuDe.Ma));
                tieuDeBoLoc = chuDe.Ten;
            }
            else
            {
                query = query.Where(_ => false);
            }
        }

        if (!string.IsNullOrEmpty(gocRiengDangChon))
        {
            var gocRieng = await context.GocRiengs
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.DangHienThi && g.DuongDan == gocRiengDangChon, cancellationToken);

            if (gocRieng is not null)
            {
                query = query.Where(s => s.SanPhamGocRiengs.Any(sg => sg.MaGocRieng == gocRieng.Ma));
                tieuDeBoLoc = gocRieng.Ten;
            }
            else
            {
                query = query.Where(_ => false);
            }
        }

        if (!string.IsNullOrEmpty(tuKhoa))
        {
            var normalizedQuery = tuKhoa.Replace('đ', 'd').Replace('Đ', 'd');
            var pattern = $"%{EscapeLikePattern(normalizedQuery)}%";
            query = query.Where(s =>
                EF.Functions.Like(
                    EF.Functions.Collate(s.TenHienThi.Replace("đ", "d").Replace("Đ", "d"), "Vietnamese_100_CI_AI"),
                    pattern,
                    "\\") ||
                EF.Functions.Like(
                    EF.Functions.Collate(s.MoTaNgan.Replace("đ", "d").Replace("Đ", "d"), "Vietnamese_100_CI_AI"),
                    pattern,
                    "\\"));
        }

        query = sapXep switch
        {
            "asc" => query.OrderBy(s => s.GiaThamKhao).ThenBy(s => s.ThuTuHienThi),
            "desc" => query.OrderByDescending(s => s.GiaThamKhao).ThenBy(s => s.ThuTuHienThi),
            _ => query.OrderBy(s => s.ThuTuHienThi)
        };

        var sanPhams = await ProjectSanPham(query).ToListAsync(cancellationToken);

        var tieuDe = !string.IsNullOrEmpty(tuKhoa)
            ? $"Kết quả cho \"{tuKhoa}\""
            : tieuDeBoLoc ?? "Tất cả món hay trong tiệm";

        return new KetQuaDanhSachSanPhamDto(
            tieuDe,
            sanPhams,
            keHangs,
            keHangDangChon,
            mucGiaDangChon,
            chuDeDangChon,
            gocRiengDangChon,
            tuKhoa,
            sapXep);
    }

    public async Task<ChiTietSanPhamDto?> LayChiTietSanPhamAsync(
        string duongDan,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(duongDan))
            return null;

        var cleanSlug = duongDan.Trim();

        var sanPham = await ProjectSanPham(
                context.SanPhams
                    .AsNoTracking()
                    .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi
                                && s.KeHang.DangHienThi
                                && s.DuongDan == cleanSlug))
            .FirstOrDefaultAsync(cancellationToken);

        if (sanPham is null)
            return null;

        var lienQuan = await ProjectSanPham(
                context.SanPhams
                    .AsNoTracking()
                    .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi
                                && s.KeHang.DangHienThi
                                && s.Ma != sanPham.Ma)
                    .OrderByDescending(s => s.KeHang.DuongDan == sanPham.DuongDanKeHang)
                    .ThenBy(s => s.ThuTuHienThi)
                    .Take(4))
            .ToListAsync(cancellationToken);

        return new ChiTietSanPhamDto(sanPham, lienQuan);
    }

    public async Task<IReadOnlyList<SanPhamDto>> LayTatCaSanPhamHienThiAsync(CancellationToken cancellationToken = default)
    {
        return await ProjectSanPham(
                context.SanPhams
                    .AsNoTracking()
                    .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi && s.KeHang.DangHienThi)
                    .OrderBy(s => s.ThuTuHienThi))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SanPhamDto>> LaySanPhamGoiYTheoChuDeVaGiaAsync(
        string duongDanChuDe,
        decimal giaToiDa,
        CancellationToken cancellationToken = default)
    {
        var matches = await ProjectSanPham(
                context.SanPhams
                    .AsNoTracking()
                    .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi
                                && s.KeHang.DangHienThi
                                && s.GiaThamKhao <= giaToiDa
                                && s.SanPhamChuDes.Any(sc => sc.ChuDe.DangHienThi && sc.ChuDe.DuongDan == duongDanChuDe))
                    .OrderBy(s => s.ThuTuHienThi))
            .ToListAsync(cancellationToken);

        if (matches.Count > 0)
            return matches;

        return await ProjectSanPham(
                context.SanPhams
                    .AsNoTracking()
                    .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi
                                && s.KeHang.DangHienThi
                                && s.GiaThamKhao <= giaToiDa)
                    .OrderBy(s => s.ThuTuHienThi)
                    .Take(2))
            .ToListAsync(cancellationToken);
    }

    private static string EscapeLikePattern(string input) =>
        input.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");

    private static IQueryable<SanPhamDto> ProjectSanPham(IQueryable<SanPham> query)
    {
        return query.Select(s => new SanPhamDto(
            s.Ma,
            s.DuongDan,
            s.TenHienThi,
            s.GiaThamKhao,
            s.KeHang.DuongDan,
            s.KeHang.Ten,
            s.ChuNhanNoi,
            s.MauNhanNoi,
            s.MoTaNgan,
            s.MoTaChiTiet,
            s.HinhChinh,
            s.LienKetTiepThi,
            s.NgayCapNhatGia));
    }
}
