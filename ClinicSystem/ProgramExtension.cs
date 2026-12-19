using ClinicSystem.Context;
using ClinicSystem.SeedingData;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateAndSeedingAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();

            await dbContext.Database.MigrateAsync();

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "Files");
            await ClinicDataSeeding.SeedAsync(dbContext, folderPath);

                
            return app;
        }

    }
}
