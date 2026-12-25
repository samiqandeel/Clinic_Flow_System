using ClinicFlow.Application.Common.Errors;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application.Features.Appointments.Dtos;
using ClinicFlow.Application.Features.Appointments.Mappers;
using ClinicFlow.domain.Appointments;
using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Patiants;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Application.Features.Appointments.Commands.BookAppointment;

public class BookAppointmentCommandHandler(
    ILogger<BookAppointmentCommandHandler> logger,
    IAppDbcontext context,
    HybridCache cache,
    TimeProvider clock,
    ClinicRules rules
    )
    : IRequestHandler<BookAppointmentCommand, Result<AppointmentDto>>
{
    private readonly ILogger<BookAppointmentCommandHandler> _logger = logger;
    private readonly IAppDbcontext _context = context;
    private readonly HybridCache _cache = cache;
    private readonly TimeProvider _clock = clock;
    private readonly ClinicRules rules = rules;

    public async Task<Result<AppointmentDto>> Handle(BookAppointmentCommand command, CancellationToken ct)
    {
        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == command.ClinicId, ct);

        if (clinic is null)
        {
            _logger.LogWarning("Clinic {ClinicId} not found for booking.", command.ClinicId);

            return ApplicationErrors.ClinicNotFound;
        }

        // ‏المريض بيتعرّف بالموبايل: لو موجود نستخدمه، لو لأ نعمله. (مفيش حسابات للمرضى).
        var phone = command.PhoneNumber.Trim();

        var patient = await _context.Patiants
            .FirstOrDefaultAsync(p => p.PhoneNumber == phone, ct);

        var isNewPatient = patient is null;

        if (patient is null)
        {
            var createPatientResult = Patiant.Create(Guid.NewGuid(), command.PatientName.Trim(), phone);

            if (createPatientResult.IsError)
            {
                return createPatientResult.Errors;
            }

            patient = createPatientResult.Value;
            _context.Patiants.Add(patient);
        }
        else
        {
            // ‏مريض موجود: مينفعش يحجز مرتين في نفس العيادة ونفس اليوم.
            var patientId = patient.Id;

            var alreadyBooked = await _context.Appointments.AnyAsync(
                a => a.PatientId == patientId
                     && a.ClinicId == command.ClinicId
                     && a.Date == command.Date
                     && (a.Status == Status.Scheduled || a.Status == Status.InProgress),
                ct);

            if (alreadyBooked)
            {
                _logger.LogWarning("Patient {PatientId} already booked in clinic {ClinicId} on {Date}.", patient.Id, command.ClinicId, command.Date);

                return ApplicationErrors.AppointmentPatientAlreadyBooked;
            }
        }

        // ‏ آخر رقم (شامل الملغي) وهل الجلسة اتفتحت
        var lastNumber = await _context.Appointments
            .Where(a => a.ClinicId == command.ClinicId && a.Date == command.Date)
            .MaxAsync(a => (int?)a.Number, ct) ?? 0;

        var sessionStarted = await _context.ClinicSessions
            .AnyAsync(s => s.ClinicId == command.ClinicId && s.Date == command.Date, ct);

        var bookingContext = new BookingContext(lastNumber, sessionStarted);

        var bookResult = clinic.BookAppointment(
            Guid.NewGuid(),
            patient.Id,
            command.Date,
            bookingContext,
            rules,
            _clock,
            command.Notes?.Trim());

        if (bookResult.IsError)
        {
            return bookResult.Errors;
        }

        _context.Appointments.Add(bookResult.Value);

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            // ‏غالبًا اتنين حجزوا في نفس اللحظة وخدوا نفس الرقم (الـ unique index في الـ DB منعهم).
            _logger.LogWarning(ex, "Booking failed while saving. Clinic {ClinicId}, date {Date}.", command.ClinicId, command.Date);

            return ApplicationErrors.AppointmentNumberAlreadyTaken;
        }

        await _cache.RemoveByTagAsync("appointments", ct);

        if (isNewPatient)
        {
            await _cache.RemoveByTagAsync("patiants", ct);
        }

        _logger.LogInformation(
            "Appointment booked. Id: {AppointmentId}, Clinic: {ClinicId}, Date: {Date}, Number: {Number}",
            bookResult.Value.Id, command.ClinicId, command.Date, bookResult.Value.Number);

        return bookResult.Value.ToDto(clinic.Name!, patient.Name!, patient.PhoneNumber!);
    }
}
