
using MediatR;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

public class CreateAnnouncementCommand : IRequest<AnnouncementDto>
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int OrganizationUnitId { get; set; }
}