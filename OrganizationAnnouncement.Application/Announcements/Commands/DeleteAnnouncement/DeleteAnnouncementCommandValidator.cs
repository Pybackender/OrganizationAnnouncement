using FluentValidation;
using OrganizationAnnouncement.Application.Announcements.Commands;

namespace OrganizationAnnouncement.Application.Announcements.Commands.DeleteAnnouncement;

public class DeleteAnnouncementCommandValidator : AbstractValidator<DeleteAnnouncementCommand>
{
    public DeleteAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Invalid announcement ID");
    }
}
