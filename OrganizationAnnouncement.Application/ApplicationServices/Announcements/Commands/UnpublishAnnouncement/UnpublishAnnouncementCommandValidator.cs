using FluentValidation;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.UnpublishAnnouncement;

public class UnpublishAnnouncementCommandValidator : AbstractValidator<UnpublishAnnouncementCommand>
{
    public UnpublishAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Invalid announcement ID");
    }
}
