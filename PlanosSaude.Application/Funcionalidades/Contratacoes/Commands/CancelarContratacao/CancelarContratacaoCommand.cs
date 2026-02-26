using MediatR;

namespace PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CancelarContratacao;

public sealed record CancelarContratacaoCommand(Guid Id) : IRequest;