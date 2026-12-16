
using ClinicFlow.Application.Features.Patiants.Dtos;
using ClinicFlow.domain.Patiants;

namespace ClinicFlow.Application.Features.Patiants.Mappers;

public static class PatiantMapper
{
    public static PatiantDto ToDto(this Patiant entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new PatiantDto
        {
            PatiantsId = entity.Id,
            Name = entity.Name!,
            PhoneNumber = entity.PhoneNumber!,
        };
    }

    public static List<PatiantDto> ToDtos(this IEnumerable<Patiant> entities)
    {
        return [.. entities.Select(e => e.ToDto())];
    }

}