using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Services;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Domain.Users.Repositories;
using OrganizationAnnouncement.Infrastructure.Persistence.Context;
using OrganizationAnnouncement.Infrastructure.Persistence.Repositories.Announcements;
using OrganizationAnnouncement.Infrastructure.Persistence.Repositories.OrganizationUnits;
using OrganizationAnnouncement.Infrastructure.Persistence.Repositories.Users;
using OrganizationAnnouncement.Infrastructure.Persistence.UnitOfWorks;
using OrganizationAnnouncement.Infrastructure.Users.Services;
using OrganizationAnnouncement.Infrastructure.Security;

namespace OrganizationAnnouncement.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
        services.AddScoped<IOrganizationUnitRepository, OrganizationUnitRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAnnouncementReadRepository, AnnouncementReadRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
