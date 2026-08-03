using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;

namespace Purintify_Backend.Api.Data
{
    public static class DataExtenssion
    {
        public static void MigrateDb(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<PurintifyContext>();
            dbContext.Database.Migrate();
        }
    }
}
