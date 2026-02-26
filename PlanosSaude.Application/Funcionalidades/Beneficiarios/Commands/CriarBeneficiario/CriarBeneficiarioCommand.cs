using MediatR;
using PlanosSaude.Application.Funcionalidades.Beneficiarios;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.CriarBeneficiario;

public sealed record CriarBeneficiarioCommand(
    string Nome,
    string Cpf,
    DateTime DataNascimento,
    string Email,
    string Telefone
) : IRequest<BeneficiarioDto>;
