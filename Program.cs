using Microsoft.EntityFrameworkCore;
using RetailPMV.Data;
using RetailPMV.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios
builder.Services.AddControllersWithViews().AddNewtonsoftJson();

var connection = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=RetailPmvDb;Trusted_Connection=True;MultipleActiveResultSets=true";
builder.Services.AddRetailServices(connection);

var app = builder.Build();

// Migraciones y seed en startup (intentar migrar; si no hay migraciones, asegurar creación y seed)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        // Intentamos migrar si existen migraciones
        try { db.Database.Migrate(); } catch { }

        // FORZAR recreación de la BD aquí (conveniencia local): borrar y crear para asegurar esquema y seed
        try
        {
            db.Database.EnsureDeleted();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
            logger.LogWarning("Database deleted to ensure clean seed (forced).");
        }
        catch { }

        try { db.Database.EnsureCreated(); } catch { }
        try { DbInitializer.Seed(db); } catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
            logger.LogError(ex, "Seed failed");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
        logger.LogError(ex, "Error applying migrations or seeding database");
    }
}

// Configuración mínima de pipeline y rutas
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();