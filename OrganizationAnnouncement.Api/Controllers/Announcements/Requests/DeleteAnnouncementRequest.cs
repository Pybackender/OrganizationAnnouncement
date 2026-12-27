using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class DeleteAnnouncementRequest
{
    public DeleteAnnouncementCommand ToCommand(
        int id,
        int userId,
        string role)
    {
        return new DeleteAnnouncementCommand
        {
            Id = id,
            UserId = userId,
            Role = role
        };
    }
}