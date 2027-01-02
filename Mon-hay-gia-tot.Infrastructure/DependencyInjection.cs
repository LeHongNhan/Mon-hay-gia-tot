using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Application.Services;
using Mon_hay_gia_tot.Infrastructure.Persistence;
using Mon_hay_gia_tot.Infrastructure.Services;

namespace Mon_hay_gia_tot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Thiếu chuỗi kết nối 'ConnectionStrings:DefaultConnection' trong cấu hình (appsettings, User Secrets hoặc biến môi trường).");
        }

        services.AddDbContext<MonHayGiaTotDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(MonHayGiaTotDbContext).Assembly.FullName)));

        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<IClickTrackingService, ClickTrackingService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<ISiteContentService, SiteContentService>();
        services.AddScoped<IDongBoGiaShopeeService, ShopeePriceSyncNotConfiguredService>();

        return services;
    }
}
