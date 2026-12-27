using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class PublishAnnouncementRequest
{
    public PublishAnnouncementCommand ToCommand(int id, int userId, string role)
    {
        return new PublishAnnouncementCommand
        {
            Id = id,
            UserId = userId,
            Role = role
        };
    }
}