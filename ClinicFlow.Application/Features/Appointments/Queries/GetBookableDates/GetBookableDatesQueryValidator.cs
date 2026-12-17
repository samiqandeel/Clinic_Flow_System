using FluentValidation;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetBookableDates;

public sealed class GetBookableDatesQueryValidator : AbstractValidator<GetBookableDatesQuery>
{
    public GetBookableDatesQueryValidator()
    {
        RuleFor(request => request.ClinicId)
            .NotEmpty()
            .WithErrorCode("ClinicId_Is_Required")
            .WithMessage("ClinicId is required.");
    }
}
