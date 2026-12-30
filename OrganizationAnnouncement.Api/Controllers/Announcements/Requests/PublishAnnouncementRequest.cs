using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class PublishAnnouncementRequest
{
    public PublishAnnouncementCommand ToCommand(int id)
    {
        return new PublishAnnouncementCommand
        {
            Id = id,
        };
    }
}