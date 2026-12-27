using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class UpdateAnnouncementRequest
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public UpdateAnnouncementCommand ToCommand(int id, int userId, string role)
    {
        return new UpdateAnnouncementCommand
        {
            Id = id,
            Title = Title,
            Content = Content,
            UserId = userId,
            Role = role
        };
    }
}