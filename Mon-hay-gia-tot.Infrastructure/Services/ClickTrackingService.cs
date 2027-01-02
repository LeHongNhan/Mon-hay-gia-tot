using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Domain.Constants;
using Mon_hay_gia_tot.Domain.Entities;
using Mon_hay_gia_tot.Infrastructure.Persistence;

namespace Mon_hay_gia_tot.Infrastructure.Services;

public class ClickTrackingService(
    MonHayGiaTotDbContext context,
    IConfiguration configuration) : IClickTrackingService
{
    private static readonly string[] BotKeywords =
    [
        "bot", "crawl", "spider", "slurp", "facebookexternalhit", "tiktok", "preview", "headless"
    ];

    public async Task<string?> GhiLuotBamVaLayLienKetAsync(
        string duongDanSanPham,
        ThongTinLienKetClickDto thongTin,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(duongDanSanPham))
            return null;

        var cleanSlug = duongDanSanPham.Trim();

        var product = await context.SanPhams
            .AsNoTracking()
            .Where(s => s.TrangThai == TrangThaiSanPham.DangHienThi
                        && s.KeHang.DangHienThi
                        && s.DuongDan == cleanSlug)
            .Select(s => new { s.Ma, s.LienKetTiepThi })
            .FirstOrDefaultAsync(cancellationToken);

        if (product is null || string.IsNullOrWhiteSpace(product.LienKetTiepThi))
            return null;

        var userAgent = Truncate(thongTin.TrinhDuyet, 1000);
        var laBot = !string.IsNullOrEmpty(userAgent)
                    && BotKeywords.Any(k => userAgent.Contains(k, StringComparison.OrdinalIgnoreCase));

        var luotBam = new LuotBam
        {
            MaSanPham = product.Ma,
            TrangNguon = Truncate(thongTin.TrangNguon, 100),
            ViTriNutBam = Truncate(thongTin.ViTriNutBam, 50),
            NguonTruyCap = Truncate(thongTin.NguonTruyCap, 100),
            DuongDanTruocKhiBam = Truncate(thongTin.DuongDanTruocKhiBam, 2000),
            MaBamDiaChiIp = BamDiaChiIp(thongTin.DiaChiIp),
            TrinhDuyet = userAgent,
            LaBot = laBot,
            ThoiDiemBam = DateTime.UtcNow
        };

        context.LuotBams.Add(luotBam);
        await context.SaveChangesAsync(cancellationToken);

        return product.LienKetTiepThi;
    }

    private string? BamDiaChiIp(string? diaChiIp)
    {
        if (string.IsNullOrWhiteSpace(diaChiIp))
            return null;

        var salt = configuration["BaoMat:SaltBamIp"] ?? string.Empty;
        var inputBytes = Encoding.UTF8.GetBytes(diaChiIp.Trim());

        byte[] hashBytes = string.IsNullOrEmpty(salt)
            ? SHA256.HashData(inputBytes)
            : HMACSHA256.HashData(Encoding.UTF8.GetBytes(salt), inputBytes);

        return Convert.ToHexStringLower(hashBytes);
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
    }
}
