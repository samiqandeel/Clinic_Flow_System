using ClinicFlow.domain.Common.Results;
using ClinicFlow.domain.Common.Results.Abstraction;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.Application.Common.Behaviours
{
    internal class ValidsationBehaviour<TRequest, TResponse>(IValidator<TRequest>? validator = null)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
        where TResponse : IResult
    {
        public IValidator<TRequest>? _validator { get; } = validator;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken ct)
        {
            if (_validator == null)
                return await next(ct);

            var validationResult = await _validator.ValidateAsync(request, ct);

            if (validationResult.IsValid)
                return await next(ct);

            var errors = validationResult.Errors
           .ConvertAll(error => Error.Validation(
               code: error.PropertyName,
               discription: error.ErrorMessage));

            return (dynamic)errors;
        }
    }
}
