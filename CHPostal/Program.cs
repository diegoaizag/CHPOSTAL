using CHPostal.Data;
using CHPostal.Services;
using Microsoft.EntityFrameworkCore;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // DbContext -> SQL Server 2019 Standard (instancia externa)
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Default"),
                sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null)));

        builder.Services.AddControllersWithViews();

        // Servicios de dominio
        builder.Services.AddScoped<IDollAssignmentService, DollAssignmentService>();
        builder.Services.AddScoped<ILetterService, LetterService>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();             // crea BD/tablas si faltan
            await SeedData.RunAsync(db);       // opcional
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();
        // NO Identity -> no Authentication/Authorization aquí

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}