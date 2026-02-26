using MediatR;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.RemoverBeneficiario;

public sealed record RemoverBeneficiarioCommand(Guid Id) : IRequest;