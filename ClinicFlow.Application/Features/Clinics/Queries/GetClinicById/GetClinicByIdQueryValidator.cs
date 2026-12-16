using FluentValidation;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetClinicById;

public sealed class GetClinicByIdQueryValidator : AbstractValidator<GetClinicByIdQuery>
{
    public GetClinicByIdQueryValidator()
    {
        RuleFor(request => request.ClinicId)
            .NotEmpty()
            .WithErrorCode("ClinicId_Is_Required")
            .WithMessage("ClinicId is required.");
    }
}
