using PlanosSaude.Domain.Enums;

namespace PlanosSaude.Application.Funcionalidades.Planos;

public sealed record PlanoDto(
    Guid Id,
    string Nome,
    string Codigo,
    decimal CustoMensal,
    Cobertura Cobertura
);