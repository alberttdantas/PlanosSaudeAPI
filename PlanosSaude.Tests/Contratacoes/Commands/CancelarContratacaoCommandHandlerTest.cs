using Moq;
using PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CancelarContratacao;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Contratacoes.Commands;

public class CancelarContratacaoCommandHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;

    public CancelarContratacaoCommandHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task CancelarContratacao_Sucesso()
    {
        // arrange
        var contratacao = new Contratacao(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.Date);
        _unitOfWork.Setup(x => x.Contratacoes.ObterPorIdAsync(contratacao.Id)).ReturnsAsync(contratacao);
        var handler = new CancelarContratacaoCommandHandler(_unitOfWork.Object);

        // act
        await handler.Handle(new CancelarContratacaoCommand(contratacao.Id), CancellationToken.None);

        // assert
        _unitOfWork.Verify(x => x.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task CancelarContratacao_NaoEncontrada_Falha()
    {
        // arrange
        _unitOfWork.Setup(x => x.Contratacoes.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Contratacao?)null);
        var handler = new CancelarContratacaoCommandHandler(_unitOfWork.Object);

        // act & assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(new CancelarContratacaoCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task CancelarContratacao_JaCancelada_Falha()
    {
        // arrange
        var contratacao = new Contratacao(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.Date);
        contratacao.Cancelar();
        _unitOfWork.Setup(x => x.Contratacoes.ObterPorIdAsync(contratacao.Id)).ReturnsAsync(contratacao);
        var handler = new CancelarContratacaoCommandHandler(_unitOfWork.Object);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new CancelarContratacaoCommand(contratacao.Id), CancellationToken.None));
    }
}
