using MediatR;
using Microsoft.AspNetCore.Mvc;
using PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CancelarContratacao;
using PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CriarContratacao;
using PlanosSaude.Application.Funcionalidades.Contratacoes.Queries.ObterTodasContratacoesPorBeneficiario;

namespace PlanosSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratacoesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContratacoesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("beneficiario/{beneficiarioId:guid}")]
    public async Task<IActionResult> ObterTodosPorBeneficiario(Guid beneficiarioId)
        => Ok(await _mediator.Send(new ObterTodasContratacoesPorBeneficiarioQuery(beneficiarioId)));

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarContratacaoCommand command)
        => Ok(await _mediator.Send(command));

    [HttpPatch("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id)
    {
        await _mediator.Send(new CancelarContratacaoCommand(id));
        return NoContent();
    }
}