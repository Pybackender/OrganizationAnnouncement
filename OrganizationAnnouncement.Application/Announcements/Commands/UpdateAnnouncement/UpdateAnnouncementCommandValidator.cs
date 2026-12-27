using FluentValidation;

namespace OrganizationAnnouncement.Application.Announcements.Commands.UpdateAnnouncement;

public class UpdateAnnouncementCommandValidator
    : AbstractValidator<UpdateAnnouncementCommand>
{
    public UpdateAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(5000);
    }
}
