using ClinicFlow.Application.Features.Assistants.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Assistants.Queries.GetAssistants;

// ‏اتحولت لـ IRequest عادي (مش ICachedQuery): فيها فحص "الدكتور بس" جوّه الـ Handler،
// ‏والكاش بيشتغل قبل الـ Handler فكان هيتخطى الفحص ده. وقايمة الفريق صغيرة ومش بتتطلب كاش.
public sealed record GetAssistantQuery() : IRequest<Result<List<AssistantDto>>>;
