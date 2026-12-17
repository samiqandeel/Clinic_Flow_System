using ClinicFlow.domain.Employee;
using ClinicFlow.Application.Features.Assistants.Dtos;

namespace ClinicFlow.Application.Features.Assistants.Mappers;

public static class AssistanMapper
{
    // ‏الإيميل جاي من الـ Identity، وأسماء العيادات من جدول العيادات، فبنبعتهم صراحة.
    public static AssistantDto ToDto(
        this Employee employee,
        string email,
        IReadOnlyDictionary<Guid, string> clinicNames)
    {
        return new AssistantDto
        {
            AssistantId = employee.Id,
            Name = employee.FullName,
            Email = email,
            IsActive = employee.IsActive,
            ClinicIds = [.. employee.ClinicIds],
            ClinicNames = [.. employee.ClinicIds.Select(id => clinicNames.GetValueOrDefault(id, string.Empty))],
        };
    }

    public static List<AssistantDto> ToDtos(
        this IEnumerable<Employee> entities,
        IReadOnlyDictionary<string, string> emails,
        IReadOnlyDictionary<Guid, string> clinicNames)
    {
        return [.. entities.Select(e => e.ToDto(emails.GetValueOrDefault(e.Id.ToString(), string.Empty), clinicNames))];
    }
}
