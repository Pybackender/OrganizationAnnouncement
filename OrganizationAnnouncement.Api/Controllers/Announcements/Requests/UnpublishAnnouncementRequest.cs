using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class UnpublishAnnouncementRequest
{
    public UnpublishAnnouncementCommand ToCommand(int id, int userId, string role)
    {
        return new UnpublishAnnouncementCommand
        {
            Id = id,
            UserId = userId,
            Role = role
        };
    }
}