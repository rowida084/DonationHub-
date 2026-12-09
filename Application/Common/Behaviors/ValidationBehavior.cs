using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, 
            RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var validationError = new List<ValidationFailure>();
            foreach (var validator in _validators)
            {
                var validatorResult = await validator.ValidateAsync(request,cancellationToken);
                validationError.AddRange(validatorResult.Errors);
            }
            if(validationError.Count > 0)
            {
                throw new ValidationException(validationError);
            }
            return await next(cancellationToken);
        }
    }
}
