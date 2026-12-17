using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.domain.Appointments;

namespace ClinicFlow.Application.Features.Appointments.Mappers;

public static class AppointmentMapper
{
    // ‏الأسماء بتتبعت صراحة، لأن الحجز الجديد ملوش Patient/Clinic محمّلين.
    public static AppointmentDto ToDto(this Appointment entity, string clinicName, string patientName, string phoneNumber)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new AppointmentDto
        {
            AppointmentId = entity.Id,
            ClinicId = entity.ClinicId,
            ClinicName = clinicName,
            PatientId = entity.PatientId,
            PatientName = patientName,
            PhoneNumber = phoneNumber,
            Date = entity.Date,
            Number = entity.Number,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            Status = entity.Status,
        };
    }

    public static DayAppointmentItemDto ToItemDto(this Appointment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new DayAppointmentItemDto
        {
            AppointmentId = entity.Id,
            Number = entity.Number,
            StartTime = entity.StartTime,
            PatientName = entity.Patient.Name!,
            PhoneNumber = entity.Patient.PhoneNumber!,
            Status = entity.Status,
        };
    }

    public static List<DayAppointmentItemDto> ToItemDtos(this IEnumerable<Appointment> entities)
    {
        return [.. entities.Select(e => e.ToItemDto())];
    }
}
