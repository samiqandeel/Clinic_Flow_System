using FluentValidation;

namespace ClinicFlow.Application.Features.ClinicSessions.Queries.GetCurrentSession;

public sealed class GetCurrentSessionQueryValidator : AbstractValidator<GetCurrentSessionQuery>
{
    public GetCurrentSessionQueryValidator()
    {
        RuleFor(request => request.ClinicId)
            .NotEmpty()
            .WithErrorCode("ClinicId_Is_Required")
            .WithMessage("ClinicId is required.");
    }
}
