using OrganizationAnnouncement.Application.ApplicationServices.Announcements.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAllAnnouncements;

public class GetAllAnnouncementsQueryResponse : List<AnnouncementDto>
{
    public GetAllAnnouncementsQueryResponse(IEnumerable<AnnouncementDto> announcements)
        : base(announcements)
    {
    }
}
