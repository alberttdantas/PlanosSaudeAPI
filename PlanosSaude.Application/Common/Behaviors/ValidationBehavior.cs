using FluentValidation;
using MediatR;

namespace PlanosSaude.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var contexto = new ValidationContext<TRequest>(request);

        var erros = validators
            .Select(v => v.Validate(contexto))
            .SelectMany(r => r.Errors)
            .Where(e => e is not null)
            .ToList();

        if (erros.Count != 0)
            throw new ValidationException(erros);

        return await next();
    }
}
