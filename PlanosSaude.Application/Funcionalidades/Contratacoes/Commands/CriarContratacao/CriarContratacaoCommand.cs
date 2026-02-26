using MediatR;
using PlanosSaude.Application.Funcionalidades.Contratacoes;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CriarContratacao;

public sealed record CriarContratacaoCommand(
    Guid BeneficiarioId,
    Guid PlanoId,
    DateTime DataInicio
) : IRequest<ContratacaoDto>;
