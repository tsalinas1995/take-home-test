using Fundo.Applications.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Fundo.Applications.WebApi.Extensions
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            dbContext.Database.Migrate();
        }
    }
}
