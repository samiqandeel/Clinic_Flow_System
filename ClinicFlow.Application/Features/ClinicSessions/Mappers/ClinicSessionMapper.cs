using ClinicFlow.Application.Features.ClinicSessions.Dtos;
using ClinicFlow.domain.Clinics;

namespace ClinicFlow.Application.Features.ClinicSessions.Mappers;

public static class ClinicSessionMapper
{
    public static ClinicSessionDto ToDto(this ClinicSession entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new ClinicSessionDto
        {
            SessionId = entity.Id,
            ClinicId = entity.ClinicId,
            Date = entity.Date,
            CurrentNumber = entity.CurrentNumber,
            State = entity.State,
        };
    }

    public static List<ClinicSessionDto> ToDtos(this IEnumerable<ClinicSession> entities)
    {
        return [.. entities.Select(e => e.ToDto())];
    }
}
