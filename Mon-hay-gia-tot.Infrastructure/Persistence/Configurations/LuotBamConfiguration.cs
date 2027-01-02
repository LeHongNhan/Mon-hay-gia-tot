using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class LuotBamConfiguration : IEntityTypeConfiguration<LuotBam>
{
    public void Configure(EntityTypeBuilder<LuotBam> builder)
    {
        builder.ToTable("LuotBam");
        builder.HasKey(x => x.Ma);

        builder.HasIndex(x => new { x.MaSanPham, x.ThoiDiemBam });

        builder.Property(x => x.TrangNguon).HasMaxLength(100);
        builder.Property(x => x.ViTriNutBam).HasMaxLength(50);
        builder.Property(x => x.NguonTruyCap).HasMaxLength(100);
        builder.Property(x => x.DuongDanTruocKhiBam).HasMaxLength(2000);
        builder.Property(x => x.MaBamDiaChiIp).HasMaxLength(128);
        builder.Property(x => x.TrinhDuyet).HasMaxLength(1000);
        builder.Property(x => x.ThoiDiemBam).HasColumnType("datetime2");

        builder.HasOne(x => x.SanPham)
            .WithMany(s => s.LuotBams)
            .HasForeignKey(x => x.MaSanPham)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
