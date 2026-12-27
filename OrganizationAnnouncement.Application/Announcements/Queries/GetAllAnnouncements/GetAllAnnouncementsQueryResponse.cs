using OrganizationAnnouncement.Application.Announcements.DTOs;

namespace OrganizationAnnouncement.Application.Announcements.Queries.GetAllAnnouncements;

public class GetAllAnnouncementsQueryResponse : List<AnnouncementDto>
{
    public GetAllAnnouncementsQueryResponse(IEnumerable<AnnouncementDto> announcements)
        : base(announcements)
    {
    }
}
