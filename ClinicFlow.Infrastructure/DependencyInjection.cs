using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Infrastructure.Data;
using ClinicFlow.Infrastructure.Data.Interceptors;
using ClinicFlow.Infrastructure.Identity;
using ClinicFlow.Infrastructure.RealTime;
using ClinicFlow.Infrastructure.Services;
using ClinicFlow.Infrastructure.Settings;


using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {

        // Clinic Settings 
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
       
        // Time provider
        services.AddSingleton(TimeProvider.System);

        // DbContext 
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        ArgumentNullException.ThrowIfNull(connectionString);

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IAppDbcontext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<ApplicationDbContextInitialiser>();

        // identity service

        services
     .AddIdentityCore<AppUser>(options =>
     {
         options.Password.RequiredLength = 8;
         options.Password.RequireDigit = false;
         options.Password.RequireNonAlphanumeric = false;
         options.Password.RequireUppercase = false;
         options.Password.RequireLowercase = false;
         options.Password.RequiredUniqueChars = 1;

         options.User.RequireUniqueEmail = true;

         options.Lockout.MaxFailedAccessAttempts = 5;
         options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

         options.SignIn.RequireConfirmedAccount = false;
     })
     .AddRoles<IdentityRole>()
     .AddEntityFrameworkStores<AppDbContext>()
     .AddDefaultTokenProviders();

        services.AddTransient<IIdentityService, IdentityService>();

        // hybrid cache
        services.AddHybridCache(options => options.DefaultEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = TimeSpan.FromMinutes(10), // L2, L3
            LocalCacheExpiration = TimeSpan.FromSeconds(30), // L1
        });
        
        // jwt token provider

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            var jwtSettings = configuration.GetSection("JwtSettings");

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                       Encoding.UTF8.GetBytes(jwtSettings["Secret"]!)),
            };
        });
        
        services.AddScoped<ITokenProvider, TokenProvider>();

        services.AddAuthorizationBuilder();


        // ‏SignalR والإشعارات.
        services.AddSignalR();
        services.AddScoped<IAppointmentrNotifier, SignalRAppointmentNotifier>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}