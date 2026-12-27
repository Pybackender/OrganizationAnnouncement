using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class CreateAnnouncementRequest
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int OrganizationUnitId { get; set; }

    public CreateAnnouncementCommand ToCommand(int userId, string role)
    {
        return new CreateAnnouncementCommand
        {
            Title = Title,
            Content = Content,
            OrganizationUnitId = OrganizationUnitId,
            UserId = userId,
            Role = role
        };
    }
}