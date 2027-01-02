using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class SanPhamConfiguration : IEntityTypeConfiguration<SanPham>
{
    public void Configure(EntityTypeBuilder<SanPham> builder)
    {
        builder.ToTable("SanPham", table =>
        {
            table.HasCheckConstraint("CK_SanPham_GiaThamKhao", "[GiaThamKhao] >= 0");
            table.HasCheckConstraint("CK_SanPham_GiaGoc", "[GiaGoc] IS NULL OR [GiaGoc] >= 0");
            table.HasCheckConstraint("CK_SanPham_TrangThai", "[TrangThai] IN (N'Nhap', N'DangHienThi', N'An')");
            table.HasCheckConstraint("CK_SanPham_NguonDuLieu", "[NguonDuLieu] IN (N'NhapTay', N'ShopeeApi')");
            table.HasCheckConstraint("CK_SanPham_MauNhanNoi", "[MauNhanNoi] IS NULL OR [MauNhanNoi] IN (N'Xanh', N'Cam', N'Tim')");
        });

        builder.HasKey(x => x.Ma);

        builder.Property(x => x.DuongDan).HasMaxLength(150).IsRequired();
        builder.HasIndex(x => x.DuongDan).IsUnique();

        builder.HasIndex(x => new { x.MaShopShopee, x.MaSanPhamShopee })
            .IsUnique()
            .HasFilter("[MaShopShopee] IS NOT NULL AND [MaSanPhamShopee] IS NOT NULL");

        builder.HasIndex(x => new { x.TrangThai, x.ThuTuHienThi });
        builder.HasIndex(x => new { x.TrangThai, x.LaMonNoiBat, x.ThuTuNoiBat });

        builder.Property(x => x.TenHienThi).HasMaxLength(250).IsRequired();
        builder.Property(x => x.GiaThamKhao).HasColumnType("decimal(18,0)");
        builder.Property(x => x.GiaGoc).HasColumnType("decimal(18,0)");
        builder.Property(x => x.ChuNhanNoi).HasMaxLength(50);
        builder.Property(x => x.MauNhanNoi).HasMaxLength(30);
        builder.Property(x => x.MoTaNgan).HasMaxLength(300).IsRequired();
        builder.Property(x => x.MoTaChiTiet).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.HinhChinh).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.LienKetTiepThi).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.TrangThai).HasMaxLength(30).IsRequired();
        builder.Property(x => x.LoiDongBoCuoi).HasMaxLength(500);
        builder.Property(x => x.NguonDuLieu).HasMaxLength(30).IsRequired();
        builder.Property(x => x.NgayCapNhatGia).HasColumnType("datetime2");
        builder.Property(x => x.LanDongBoGiaCuoi).HasColumnType("datetime2");
        builder.Property(x => x.NgayTao).HasColumnType("datetime2");
        builder.Property(x => x.NgayCapNhat).HasColumnType("datetime2");

        builder.HasOne(x => x.KeHang)
            .WithMany(k => k.SanPhams)
            .HasForeignKey(x => x.MaKeHang)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
