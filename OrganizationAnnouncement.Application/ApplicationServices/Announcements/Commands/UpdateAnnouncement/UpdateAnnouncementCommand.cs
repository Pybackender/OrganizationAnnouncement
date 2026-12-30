using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

public class UpdateAnnouncementCommand : IRequest
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;
}