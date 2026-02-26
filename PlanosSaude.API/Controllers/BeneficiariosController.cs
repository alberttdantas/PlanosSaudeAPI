using MediatR;
using Microsoft.AspNetCore.Mvc;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.AtualizarBeneficiario;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.CriarBeneficiario;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.RemoverBeneficiario;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterBeneficiarioPorId;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterTodosBeneficiarios;

namespace PlanosSaude.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BeneficiariosController : ControllerBase
{
    private readonly IMediator _mediator;

    public BeneficiariosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos()
        => Ok(await _mediator.Send(new ObterTodosBeneficiariosQuery()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
        => Ok(await _mediator.Send(new ObterBeneficiarioPorIdQuery(id)));

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarBeneficiarioCommand command)
        => Ok(await _mediator.Send(command));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarBeneficiarioCommand command)
    {
        var commandComId = command with { Id = id };
        return Ok(await _mediator.Send(commandComId));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        await _mediator.Send(new RemoverBeneficiarioCommand(id));
        return NoContent();
    }
}
