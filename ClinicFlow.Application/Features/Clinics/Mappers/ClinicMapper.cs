using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.domain.Clinics;

namespace ClinicFlow.Application.Features.Clinics.Mappers;

public static class ClinicMapper
{
    public static ClinicDto ToDto(this Clinic entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new ClinicDto
        {
            ClinicId = entity.Id,
            Name = entity.Name!,
            City = entity.City!,
            Address = entity.Address!,
            PhoneNumber = entity.PhoneNumber,
            WorkingDays = [.. entity.WorkingDays],
        };
    }

    public static List<ClinicDto> ToDtos(this IEnumerable<Clinic> entities)
    {
        return [.. entities.Select(e => e.ToDto())];
    }
}
