using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ClinicSettings>()
            .Bind(configuration.GetSection(ClinicSettings.SectionName))
            .ValidateDataAnnotations()
            .Validate(s => s.SessionStartTime != s.SessionEndTime,
                "Session start and end times must be different.")
            .Validate(s => s.WeeklyHoliday is not null
                    && s.MaxAppointmentsPerDay * s.AppointmentDurationMinutes <= s.ToRules().SessionMinutes,
                "Appointments do not fit inside the session, or WeeklyHoliday is missing.")
            .ValidateOnStart();

        services.AddSingleton(sp => sp.GetRequiredService<IOptions<ClinicSettings>>().Value.ToRules());

        return services;
    }
}