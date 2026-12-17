using FluentValidation;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetDayAppointments;

public sealed class GetDayAppointmentsQueryValidator : AbstractValidator<GetDayAppointmentsQuery>
{
    public GetDayAppointmentsQueryValidator()
    {
        RuleFor(request => request.ClinicId)
            .NotEmpty()
            .WithErrorCode("ClinicId_Is_Required")
            .WithMessage("ClinicId is required.");
    }
}
