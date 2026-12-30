using MediatR;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAllAnnouncements;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries;

public class GetAllAnnouncementsQuery : IRequest<GetAllAnnouncementsQueryResponse>
{
    public string? Title { get; set; }
    public bool? IsPublished { get; set; }
    public int? OrganizationUnitId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public bool? IsRead { get; set; }
}