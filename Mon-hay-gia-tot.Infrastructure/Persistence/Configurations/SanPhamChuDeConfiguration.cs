using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class SanPhamChuDeConfiguration : IEntityTypeConfiguration<SanPhamChuDe>
{
    public void Configure(EntityTypeBuilder<SanPhamChuDe> builder)
    {
        builder.ToTable("SanPhamChuDe");
        builder.HasKey(x => new { x.MaSanPham, x.MaChuDe });

        builder.HasOne(x => x.SanPham)
            .WithMany(s => s.SanPhamChuDes)
            .HasForeignKey(x => x.MaSanPham)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ChuDe)
            .WithMany(c => c.SanPhamChuDes)
            .HasForeignKey(x => x.MaChuDe)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
