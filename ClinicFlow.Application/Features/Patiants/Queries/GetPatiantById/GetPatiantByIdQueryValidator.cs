using FluentValidation;

namespace ClinicFlow.Application.Features.Patiants.Queries.GetPatiantById;

public sealed class GetPatiantByIdQueryValidator : AbstractValidator<GetPatiantByIdQuery>
{
    public GetPatiantByIdQueryValidator()
    {
        RuleFor(request => request.PatiantId)
            .NotEmpty()
            .WithErrorCode("PatiantId_Is_Required")
            .WithMessage("PatiantId is required.");
    }
}