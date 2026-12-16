using ClinicFlow.domain.Employee;
using ClinicFlow.Application.Features.Assistants.Dtos;

namespace ClinicFlow.Application.Features.Assistants.Mappers;

public static class AssistanMapper
{
    public static AssistantDto ToDto(this Employee employee)
    {
        return new AssistantDto { AssistantId = employee.Id, Name = employee.FullName };
    }

    public static List<AssistantDto> ToDtos(this IEnumerable<Employee> entities)
    {
        return [.. entities.Select(l => l.ToDto())];
    }
}