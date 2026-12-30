using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class CreateAnnouncementRequest
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int OrganizationUnitId { get; set; }

    public CreateAnnouncementCommand ToCommand()
    {
        return new CreateAnnouncementCommand
        {
            Title = Title,
            Content = Content,
            OrganizationUnitId = OrganizationUnitId,
        };
    }
}