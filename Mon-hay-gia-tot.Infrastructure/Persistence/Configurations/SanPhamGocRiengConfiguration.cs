using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class SanPhamGocRiengConfiguration : IEntityTypeConfiguration<SanPhamGocRieng>
{
    public void Configure(EntityTypeBuilder<SanPhamGocRieng> builder)
    {
        builder.ToTable("SanPhamGocRieng");
        builder.HasKey(x => new { x.MaSanPham, x.MaGocRieng });

        builder.HasOne(x => x.SanPham)
            .WithMany(s => s.SanPhamGocRiengs)
            .HasForeignKey(x => x.MaSanPham)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.GocRieng)
            .WithMany(g => g.SanPhamGocRiengs)
            .HasForeignKey(x => x.MaGocRieng)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
