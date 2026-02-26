using PlanosSaude.Domain.Enums;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes;

public sealed record ContratacaoDto(
    Guid Id,
    Guid BeneficiarioId,
    string NomeBeneficiario,
    Guid PlanoId,
    string NomePlano,
    DateTime DataInicio,
    DateTime? DataFim,
    StatusContratacao Status,
    DateTime CriadoEm
);