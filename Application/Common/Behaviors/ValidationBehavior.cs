using Application.Abstractions.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
        where TResponse : IResult<TResponse>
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
                var validatorResult = await validator.ValidateAsync(request, cancellationToken);
                validationError.AddRange(validatorResult.Errors);
            }
            if (validationError.Count > 0)
            {
                var errors = validationError.GroupBy(error => error.PropertyName).ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());
                return TResponse.ValidationFailure(errors);
            }
            return await next(cancellationToken);
        }
    }
}
