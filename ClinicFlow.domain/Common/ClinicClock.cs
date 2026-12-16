using ClinicFlow.domain.Common.Constants;

namespace ClinicFlow.domain.Common
{
    /// <summary>
    /// "النهارده" بتوقيت العيادة (مش UTC)، عشان مقارنة التواريخ تبقى صح.
    /// </summary>
    public static class ClinicClock
    {
        private static readonly TimeZoneInfo Zone =
            TimeZoneInfo.FindSystemTimeZoneById(ClinicFlowConstant.ClinicTimeZoneId);

        public static DateOnly Today(TimeProvider clock) =>
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Zone).DateTime);
    }
}
