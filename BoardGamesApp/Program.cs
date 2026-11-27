using BoardGamesApp.Components;
using BoardGamesApp.Data;
using BoardGamesApp.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            string provider = builder.Configuration["DataProvider"]
                ?? throw new InvalidOperationException("Nie określono DataProvider w appsettings.json");

            provider = provider.ToUpperInvariant();
            var assembly = typeof(IBoardGameRepository).Assembly;

            string repositorySuffix = provider switch
            {
                "SQL" => "Sql",
                "FILE" => "File",
                _ => throw new InvalidOperationException($"Nieobsługiwany DataProvider: {provider}")
            };

            var gameRepositoryType = assembly.GetType($"BoardGamesApp.Data.BoardGameRepository{repositorySuffix}");
            var publisherRepositoryType = assembly.GetType($"BoardGamesApp.Data.PublisherRepository{repositorySuffix}");

            if (gameRepositoryType == null || !typeof(IBoardGameRepository).IsAssignableFrom(gameRepositoryType))
            {
                throw new InvalidOperationException("Nie znaleziono poprawnego repozytorium gier.");
            }

            if (publisherRepositoryType == null || !typeof(IPublisherRepository).IsAssignableFrom(publisherRepositoryType))
            {
                throw new InvalidOperationException("Nie znaleziono poprawnego repozytorium wydawców.");
            }

            if (provider == "SQL")
            {
                string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlite(connectionString));
            }

            builder.Services.AddScoped(
                typeof(IBoardGameRepository),
                serviceProvider => (IBoardGameRepository)ActivatorUtilities.CreateInstance(
                    serviceProvider,
                    gameRepositoryType));

            builder.Services.AddScoped(
                typeof(IPublisherRepository),
                serviceProvider => (IPublisherRepository)ActivatorUtilities.CreateInstance(
                    serviceProvider,
                    publisherRepositoryType));

            var app = builder.Build();

            if (provider == "SQL")
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                DataSeeder.SeedSql(dbContext);
            }
            else if (provider == "FILE")
            {
                DataSeeder.SeedFiles(app.Environment.ContentRootPath);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}