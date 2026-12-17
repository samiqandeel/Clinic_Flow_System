using FluentValidation;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetAppointmentById;

public sealed class GetAppointmentByIdQueryValidator : AbstractValidator<GetAppointmentByIdQuery>
{
    public GetAppointmentByIdQueryValidator()
    {
        RuleFor(request => request.AppointmentId)
            .NotEmpty()
            .WithErrorCode("AppointmentId_Is_Required")
            .WithMessage("AppointmentId is required.");
    }
}
