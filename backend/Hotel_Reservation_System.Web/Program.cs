using Hotel_Reservation_System.Web.Middlewares;
using Hotel_Reservation_System.Web.Seed;
using Hotel.Persistence.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_System.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddWebServices(builder.Configuration);
            builder.Services.AddScoped<TransactionMiddleware>();

            var app = builder.Build();

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors();

            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseMiddleware<TransactionMiddleware>();

            app.MapControllers();
            app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
            app.MapGet("/health/ready", async (AppDbContext db) =>
                await db.Database.CanConnectAsync()
                    ? Results.Ok(new { status = "ready" })
                    : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));
            app.MapFallbackToFile("index.html");

            await PrepareDatabaseAsync(app);

            await app.RunAsync();
        }

        /// <summary>
        /// Creates or migrates the schema, always seeds the roles, and seeds the demo rows only in Development.
        /// SQLite is created with EnsureCreated because the migrations are written for SQL Server.
        /// </summary>
        private static async Task PrepareDatabaseAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (db.IsSqlite)
                await db.Database.EnsureCreatedAsync();
            else
                await db.Database.MigrateAsync();

            await DatabaseSeeder.SeedRolesAsync(scope.ServiceProvider);

            if (app.Environment.IsDevelopment())
                await DatabaseSeeder.SeedDemoDataAsync(scope.ServiceProvider);
        }
    }
}
