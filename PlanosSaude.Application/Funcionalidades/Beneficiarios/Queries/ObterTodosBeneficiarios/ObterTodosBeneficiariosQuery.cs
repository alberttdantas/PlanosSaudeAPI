using MediatR;
using PlanosSaude.Application.Funcionalidades.Beneficiarios;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterTodosBeneficiarios;

public sealed record ObterTodosBeneficiariosQuery() : IRequest<IEnumerable<BeneficiarioDto>>;