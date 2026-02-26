using MediatR;
using PlanosSaude.Application.Funcionalidades.Planos;

namespace PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterPlanoPorId;

public sealed record ObterPlanoPorIdQuery(Guid Id) : IRequest<PlanoDto>;