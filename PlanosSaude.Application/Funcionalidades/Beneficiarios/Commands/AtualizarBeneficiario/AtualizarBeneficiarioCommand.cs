using MediatR;
using PlanosSaude.Application.Funcionalidades.Beneficiarios;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.AtualizarBeneficiario;

public sealed record AtualizarBeneficiarioCommand(
    Guid Id,
    string Nome,
    string Email,
    string Telefone
) : IRequest<BeneficiarioDto>;
