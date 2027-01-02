using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class BaiVietConfiguration : IEntityTypeConfiguration<BaiViet>
{
    public void Configure(EntityTypeBuilder<BaiViet> builder)
    {
        builder.ToTable("BaiViet", table =>
        {
            table.HasCheckConstraint("CK_BaiViet_LoaiBai", "[LoaiBai] IN (N'DanhSachGoiY', N'SoSanh', N'DanhGia', N'HuongDan')");
            table.HasCheckConstraint("CK_BaiViet_TrangThai", "[TrangThai] IN (N'Nhap', N'DaDang', N'An')");
        });

        builder.HasKey(x => x.Ma);

        builder.Property(x => x.DuongDan).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.DuongDan).IsUnique();
        builder.HasIndex(x => new { x.TrangThai, x.ThuTuHienThi });

        builder.Property(x => x.LoaiBai).HasMaxLength(30).IsRequired();
        builder.Property(x => x.NhanHienThi).HasMaxLength(100).IsRequired();
        builder.Property(x => x.TieuDe).HasMaxLength(300).IsRequired();
        builder.Property(x => x.TomTat).HasMaxLength(700).IsRequired();
        builder.Property(x => x.HinhChinh).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.ChuThayTheHinh).HasMaxLength(300);
        builder.Property(x => x.TieuDeSeo).HasMaxLength(300);
        builder.Property(x => x.MoTaSeo).HasMaxLength(500);
        builder.Property(x => x.NoiDungMarkdown).HasColumnType("nvarchar(max)");
        builder.Property(x => x.TrangThai).HasMaxLength(30).IsRequired();
        builder.Property(x => x.NgayDang).HasColumnType("datetime2");
        builder.Property(x => x.NgayTao).HasColumnType("datetime2");
        builder.Property(x => x.NgayCapNhat).HasColumnType("datetime2");

        builder.HasOne(x => x.KeHang)
            .WithMany(k => k.BaiViets)
            .HasForeignKey(x => x.MaKeHang)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
