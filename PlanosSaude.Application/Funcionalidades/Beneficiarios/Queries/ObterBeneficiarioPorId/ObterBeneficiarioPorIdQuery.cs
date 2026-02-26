using MediatR;
using PlanosSaude.Application.Funcionalidades.Beneficiarios;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterBeneficiarioPorId;

public sealed record ObterBeneficiarioPorIdQuery(Guid Id) : IRequest<BeneficiarioDto>;