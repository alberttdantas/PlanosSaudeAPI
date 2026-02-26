using MediatR;
using PlanosSaude.Application.Funcionalidades.Planos;

namespace PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterTodosPlanos;

public sealed record ObterTodosPlanosQuery() : IRequest<IEnumerable<PlanoDto>>;