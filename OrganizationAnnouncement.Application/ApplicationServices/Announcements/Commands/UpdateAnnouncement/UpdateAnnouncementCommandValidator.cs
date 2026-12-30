using FluentValidation;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.UpdateAnnouncement;

public class UpdateAnnouncementCommandValidator
    : AbstractValidator<UpdateAnnouncementCommand>
{
    public UpdateAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invalid announcement ID.");
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.").MaximumLength(200).WithMessage("Title must not exceed 200 characters.");
        RuleFor(x => x.Content).NotEmpty().WithMessage("Content is required.").MaximumLength(5000).WithMessage("Content must not exceed 5000 characters.");
    }
}
