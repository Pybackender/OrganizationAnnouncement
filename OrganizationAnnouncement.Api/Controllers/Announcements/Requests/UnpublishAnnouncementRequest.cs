using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class UnpublishAnnouncementRequest
{
    public UnpublishAnnouncementCommand ToCommand(int id)
    {
        return new UnpublishAnnouncementCommand
        {
            Id = id,
        };
    }
}