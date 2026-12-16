using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Identity;

namespace ClinicFlow.domain.Employee
{
   
    public sealed class Employee : AuditableEntity
    {
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public Role Role { get; private set; }
        public bool IsActive { get; private set; } = true;
        public string FullName => $"{FirstName} {LastName}";

        private readonly List<Guid> _clinicIds = [];
        public IReadOnlyCollection<Guid> ClinicIds => _clinicIds.AsReadOnly();

        private Employee()
        { }

        private Employee(Guid id, string firstName, string lastName, Role role, List<Guid> clinicIds)
            : base(id)
        {
            FirstName = firstName;
            LastName = lastName;
            Role = role;
            _clinicIds.AddRange(clinicIds);
        }

        public static Result<Employee> Create(
            Guid id, string firstName, string lastName, Role role, IReadOnlyCollection<Guid>? clinicIds)
        {
            if (id == Guid.Empty)
            {
                return EmployeeErrors.IdRequired;
            }

            if (string.IsNullOrWhiteSpace(firstName))
            {
                return EmployeeErrors.FirstNameRequired;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                return EmployeeErrors.LastNameRequired;
            }

            if (!Enum.IsDefined(role))
            {
                return EmployeeErrors.RoleInvalid;
            }

            var clinics = clinicIds?.Distinct().ToList() ?? new List<Guid>();

            if (clinics.Contains(Guid.Empty))
            {
                return EmployeeErrors.ClinicIdInvalid;
            }

            if (role == Role.Assistant && clinics.Count == 0)
            {
                return EmployeeErrors.ClinicRequiredForAssistant;
            }

            if (role == Role.Doctor && clinics.Count > 0)
            {
                return EmployeeErrors.DoctorIsNotAssignable;
            }

            return new Employee(id, firstName.Trim(), lastName.Trim(), role, clinics);
        }

        // ---------- الصلاحيات ----------

        /// <summary>
        /// ‏يقدر يدير العيادة دي؟ الدكتور آه لكل العيادات، والمساعد لعياداته بس، والحساب الموقوف لأ.
        /// </summary>
        public bool CanManage(Guid clinicId) =>
            IsActive && (Role == Role.Doctor || _clinicIds.Contains(clinicId));

        /// <summary>
        /// ‏الـ Application بتناديها في أول أي أمر يخص عيادة (حجز، التالي، قفل اليوم...).
        /// ‏لازم الفحص يتم في الـ backend، مش في الواجهة بس.
        /// </summary>
        public Result<Success> EnsureCanManage(Guid clinicId)
        {
            if (!IsActive)
            {
                return EmployeeErrors.Inactive;
            }

            if (!CanManage(clinicId))
            {
                return EmployeeErrors.ClinicAccessDenied;
            }

            return Result.Success;
        }

        // ---------- إدارة الحساب (الدكتور هو اللي بيعملها) ----------

        public Result<Updated> Deactivate()
        {
            if (Role == Role.Doctor)
            {
                return EmployeeErrors.DoctorCannotBeDeactivated;
            }

            IsActive = false;
            return Result.Updated;
        }

        public void Activate() => IsActive = true;
    }
}