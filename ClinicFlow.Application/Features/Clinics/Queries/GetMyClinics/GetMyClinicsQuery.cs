using ClinicFlow.Application.Features.Clinics.Dtos;
using ClinicFlow.domain.Common.Results;

using MediatR;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetMyClinics;

// ‏مش ICachedQuery: النتيجة بتختلف من مستخدم لمستخدم، ومفتاح الكاش كان هيبقى واحد للكل.
public sealed record GetMyClinicsQuery() : IRequest<Result<List<ClinicDto>>>;