using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class GetAllAnnouncementsRequest
{
    public string? Title { get; set; }
    public bool? IsPublished { get; set; }
    public int? OrganizationUnitId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool? IsRead { get; set; }

    public GetAllAnnouncementsQuery ToQuery()
    {
        return new GetAllAnnouncementsQuery
        {
            Title = Title,
            IsPublished = IsPublished,
            OrganizationUnitId = OrganizationUnitId,
            FromDate = FromDate,
            ToDate = ToDate,
            IsRead = IsRead,
        };
    }
}