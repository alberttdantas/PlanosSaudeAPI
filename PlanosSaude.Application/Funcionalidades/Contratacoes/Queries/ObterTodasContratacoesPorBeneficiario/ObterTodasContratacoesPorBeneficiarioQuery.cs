using MediatR;
using PlanosSaude.Application.Funcionalidades.Contratacoes;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Queries.ObterTodasContratacoesPorBeneficiario;

public sealed record ObterTodasContratacoesPorBeneficiarioQuery(Guid BeneficiarioId) : IRequest<IEnumerable<ContratacaoDto>>;