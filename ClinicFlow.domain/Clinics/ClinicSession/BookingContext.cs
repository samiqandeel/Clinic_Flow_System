namespace ClinicFlow.domain.Clinics
{
    /// <summary>
    /// ‏المعلومات اللي الـ Application بتجيبها من الـ DB قبل ما تنادي Clinic.BookAppointment.
    /// ‏الدومين ما بيروحش للـ DB، فبياخد اللقطة دي كـ input.
    /// </summary>
    /// <param name="LastNumberOfDay">
    /// ‏أعلى رقم دور اتحجز في اليوم ده، شامل الملغي والغايب (MAX مش COUNT)،
    /// ‏وإلا الأرقام هتتكرر بعد أي إلغاء. صفر لو مفيش حجوزات.
    /// </param>
    /// <param name="SessionStartedForDate">
    /// ‏فيه جلسة اتفتحت (أو اتقفلت) للعيادة في التاريخ ده؟ لو آه، الحجز فيه مقفول.
    /// </param>
    public readonly record struct BookingContext(int LastNumberOfDay, bool SessionStartedForDate);
}
