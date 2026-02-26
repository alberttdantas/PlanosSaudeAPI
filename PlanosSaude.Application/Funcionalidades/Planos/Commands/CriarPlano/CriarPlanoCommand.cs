using MediatR;
using PlanosSaude.Application.Funcionalidades.Planos;
using PlanosSaude.Domain.Enums;

namespace PlanosSaude.Application.Funcionalidades.Planos.Commands.CriarPlano;

public sealed record CriarPlanoCommand(
    string Nome,
    string Codigo,
    decimal CustoMensal,
    Cobertura Cobertura
) : IRequest<PlanoDto>;