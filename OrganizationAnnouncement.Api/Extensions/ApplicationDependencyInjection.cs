using OrganizationAnnouncement.Application.Announcements.Commands;
using Microsoft.Extensions.DependencyInjection;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.Announcements.Commands.CreateAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.DeleteAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.UpdateAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.PublishAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.UnpublishAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Queries.GetAllAnnouncements;
using OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementById;
using OrganizationAnnouncement.Application.OrganizationUnits.Commands.CreateOrganizationUnit;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetAllOrganizationUnits;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitById;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetDescendantsOrganizationUnits;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.CheckOrganizationUnitAccess;
using OrganizationAnnouncement.Application.Users.Commands.CreateUser;
using OrganizationAnnouncement.Application.Users.Queries.GetUserById;
using OrganizationAnnouncement.Application.Users.Queries.Login;
using OrganizationAnnouncement.Application.Announcements.Commands.MarkAnnouncementAsRead;
using OrganizationAnnouncement.Application.Announcements.Queries.GetUnreadAnnouncementCount;

namespace OrganizationAnnouncement.Api.Extensions;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(CreateAnnouncementCommand).Assembly));









        return services;
    }
}
