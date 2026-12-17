namespace ClinicFlow.Application.Common.Interfaces;

/// <summary>
/// ‏علامة على أي Request فيه بيانات حساسة (كلمة مرور، توكن).
/// ‏الـ Behaviours اللي بتسجّل الـ Request في الـ Logs بتخبّي محتواه لو عليه العلامة دي.
/// </summary>
public interface ISensitiveRequest;
