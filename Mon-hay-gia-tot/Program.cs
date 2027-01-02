using Microsoft.EntityFrameworkCore;
using Mon_hay_gia_tot.Infrastructure;
using Mon_hay_gia_tot.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<MonHayGiaTotDbContext>();
    await dbContext.Database.MigrateAsync();
    await DbInitializer.SeedAsync(dbContext);
}

app.UseStaticFiles();
app.MapControllers();

app.Run();
