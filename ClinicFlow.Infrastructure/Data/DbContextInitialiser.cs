using ClinicFlow.domain.Clinics;
using ClinicFlow.domain.Common;
using ClinicFlow.domain.Employee;
using ClinicFlow.domain.Identity;
using ClinicFlow.Infrastructure.Identity;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Infrastructure.Data;

public class ApplicationDbContextInitialiser(
    ILogger<ApplicationDbContextInitialiser> logger,
    AppDbContext context, UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    ClinicRules rules)
{
    private const string DefaultPassword = "Clinic@123456";

    private readonly ILogger<ApplicationDbContextInitialiser> _logger = logger;
    private readonly AppDbContext _context = context;
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;
    private readonly ClinicRules _rules = rules;

    public async Task InitialiseAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        // Default roles
        var doctorRole = new IdentityRole(nameof(Role.Doctor));

        if (_roleManager.Roles.All(r => r.Name != doctorRole.Name))
        {
            await _roleManager.CreateAsync(doctorRole);
        }

        var assistantRole = new IdentityRole(nameof(Role.Assistant));

        if (_roleManager.Roles.All(r => r.Name != assistantRole.Name))
        {
            await _roleManager.CreateAsync(assistantRole);
        }

        // Default clinics (Ids ثابتة عشان المساعدين يتربطوا بيها)
        var kafrClinicId = Guid.Parse("e726d05f-90c0-4bfa-8951-f3f713fa214c");
        var adawyClinicId = Guid.Parse("7269921a-3c10-47d7-8066-384030de7521");
        var abyarClinicId = Guid.Parse("ccd3a65f-a5a7-4502-836b-c96ea0c3dcb0");

        // Default users
        var doctor = new AppUser
        {
            Id = "dabbd25f-53d5-4130-9648-916257633dab",
            Email = "dr.shebl@clinicflow.demo",
            UserName = "dr.shebl@clinicflow.demo",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.Email != doctor.Email))
        {
            EnsureSucceeded(await _userManager.CreateAsync(doctor, DefaultPassword), doctor.Email);

            if (!string.IsNullOrWhiteSpace(doctorRole.Name))
            {
                await _userManager.AddToRolesAsync(doctor, [doctorRole.Name]);
            }
        }

        var assistantKafr = new AppUser
        {
            Id = "bf40fa2e-b9f6-4898-a93d-284145c69897",
            Email = "kafr@clinicflow.demo",
            UserName = "kafr@clinicflow.demo",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.Email != assistantKafr.Email))
        {
            EnsureSucceeded(await _userManager.CreateAsync(assistantKafr, DefaultPassword), assistantKafr.Email);

            if (!string.IsNullOrWhiteSpace(assistantRole.Name))
            {
                await _userManager.AddToRolesAsync(assistantKafr, [assistantRole.Name]);
            }
        }

        var assistantAdawy = new AppUser
        {
            Id = "4567dcf3-2f93-4a08-84dd-98cfbcd6cee4",
            Email = "adawy@clinicflow.demo",
            UserName = "adawy@clinicflow.demo",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.Email != assistantAdawy.Email))
        {
            EnsureSucceeded(await _userManager.CreateAsync(assistantAdawy, DefaultPassword), assistantAdawy.Email);

            if (!string.IsNullOrWhiteSpace(assistantRole.Name))
            {
                await _userManager.AddToRolesAsync(assistantAdawy, [assistantRole.Name]);
            }
        }

        var assistantAbyar = new AppUser
        {
            Id = "a6334d2f-11a3-4d76-8acf-505d0c764475",
            Email = "abyar@clinicflow.demo",
            UserName = "abyar@clinicflow.demo",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.Email != assistantAbyar.Email))
        {
            EnsureSucceeded(await _userManager.CreateAsync(assistantAbyar, DefaultPassword), assistantAbyar.Email);

            if (!string.IsNullOrWhiteSpace(assistantRole.Name))
            {
                await _userManager.AddToRolesAsync(assistantAbyar, [assistantRole.Name]);
            }
        }

        if (!_context.Clinics.Any())
        {
            _context.Clinics.AddRange(
            [
                Clinic.Create(kafrClinicId, "كفر الزيات", "كفر الزيات", "شارع الجمهورية، أمام مسجد الرحمن، الدور الثاني", null, [DayOfWeek.Saturday, DayOfWeek.Tuesday], _rules).Value,
                Clinic.Create(adawyClinicId, "العداوي", "العداوي", "الشارع الرئيسي، بجوار الوحدة الصحية", null, [DayOfWeek.Sunday, DayOfWeek.Thursday], _rules).Value,
                Clinic.Create(abyarClinicId, "أبيار", "أبيار", "شارع المحطة، فوق صيدلية الشفاء", null, [DayOfWeek.Monday, DayOfWeek.Wednesday], _rules).Value
            ]);
        }

        if (!_context.Employees.Any())
        {
            _context.Employees.AddRange(
            [
                Employee.Create(Guid.Parse(doctor.Id), "أحمد", "شبل", Role.Doctor, null).Value,
                Employee.Create(Guid.Parse(assistantKafr.Id), "منى", "السيد", Role.Assistant, [kafrClinicId]).Value,
                Employee.Create(Guid.Parse(assistantAdawy.Id), "هدى", "محمود", Role.Assistant, [adawyClinicId]).Value,
                Employee.Create(Guid.Parse(assistantAbyar.Id), "نادر", "فتحي", Role.Assistant, [abyarClinicId]).Value
            ]);
        }

        await _context.SaveChangesAsync();
    }

    // ‏الـ Identity بيرجّع النتيجة ولا بيرمي exception. لو كلمة المرور مش مطابقة للسياسة مثلًا،
    // ‏من غير الفحص ده الـ seed كان هيكمّل وهيعمل Employee من غير مستخدم، وإحنا مش هنعرف.
    private static void EnsureSucceeded(IdentityResult result, string? subject)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Seeding user '{subject}' failed: {string.Join("; ", result.Errors.Select(e => e.Description))}");
        }
    }
}

public static class InitialiserExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();

        await initialiser.SeedAsync();
    }
}