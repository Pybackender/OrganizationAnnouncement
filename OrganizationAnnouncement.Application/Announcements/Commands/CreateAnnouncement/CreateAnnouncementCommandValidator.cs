using FluentValidation;

namespace OrganizationAnnouncement.Application.Announcements.Commands.CreateAnnouncement;

public class CreateAnnouncementCommandValidator
    : AbstractValidator<CreateAnnouncementCommand>
{
    public CreateAnnouncementCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MaximumLength(5000);

        RuleFor(x => x.OrganizationUnitId)
            .GreaterThan(0);
    }
}
