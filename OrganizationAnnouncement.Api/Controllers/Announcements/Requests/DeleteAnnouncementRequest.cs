using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class DeleteAnnouncementRequest
{
    public DeleteAnnouncementCommand ToCommand(
        int id)
    {
        return new DeleteAnnouncementCommand
        {
            Id = id,
        };
    }
}