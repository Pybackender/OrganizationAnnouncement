using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;

namespace OrganizationAnnouncement.Infrastructure.Extensions;

public static class SqlInitializer
{
    public static async Task InitializeSqlAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var assembly = typeof(AppDbContext).Assembly;

        var files = assembly.GetManifestResourceNames()
            .Where(name => name.Contains(".StoredProcedures.")
                && name.EndsWith(".sql"))
            .OrderBy(name =>
                name.EndsWith(".GetAllAnnouncements.sql") ? 0 :
                name.EndsWith(".CountUnread.sql") ? 2 : 1)
            .ThenBy(name => name);

        foreach (var file in files)
        {
            using var stream = assembly.GetManifestResourceStream(file)!;
            using var reader = new StreamReader(stream);

            var sql = await reader.ReadToEndAsync();
            await context.Database.ExecuteSqlRawAsync(sql);
        }
    }
}
