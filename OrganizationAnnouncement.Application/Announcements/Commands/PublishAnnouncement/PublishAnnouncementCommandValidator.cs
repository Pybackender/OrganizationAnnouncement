using FluentValidation;
using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Application.Announcements.Commands.PublishAnnouncement;

public class PublishAnnouncementCommandValidator : AbstractValidator<PublishAnnouncementCommand>
{
    public PublishAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Invalid announcement ID");
    }
}
