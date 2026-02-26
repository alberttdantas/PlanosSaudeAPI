using MediatR;
using Microsoft.AspNetCore.Mvc;
using PlanosSaude.Application.Funcionalidades.Planos.Commands.CriarPlano;
using PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterPlanoPorId;
using PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterTodosPlanos;

namespace PlanosSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlanosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos()
        => Ok(await _mediator.Send(new ObterTodosPlanosQuery()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
        => Ok(await _mediator.Send(new ObterPlanoPorIdQuery(id)));

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPlanoCommand command)
        => Ok(await _mediator.Send(command));
}