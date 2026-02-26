using Moq;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.RemoverBeneficiario;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Beneficiarios.Commands;

public class RemoverBeneficiarioCommandHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;

    public RemoverBeneficiarioCommandHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task RemoverBeneficiario_Sucesso()
    {
        // arrange
        var id = Guid.NewGuid();
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(id))
            .ReturnsAsync(new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999"));
        _unitOfWork.Setup(x => x.Contratacoes.PossuiContratacaoAtivaAsync(id)).ReturnsAsync(false);
        var handler = new RemoverBeneficiarioCommandHandler(_unitOfWork.Object);

        // act
        await handler.Handle(new RemoverBeneficiarioCommand(id), CancellationToken.None);

        // assert
        _unitOfWork.Verify(x => x.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task RemoverBeneficiario_NaoEncontrado_Falha()
    {
        // arrange
        var id = Guid.NewGuid();
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(id)).ReturnsAsync((Beneficiario?)null);
        var handler = new RemoverBeneficiarioCommandHandler(_unitOfWork.Object);

        // act & assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(new RemoverBeneficiarioCommand(id), CancellationToken.None));
    }

    [Fact]
    public async Task RemoverBeneficiario_ComContratacaoAtiva_Falha()
    {
        // arrange
        var id = Guid.NewGuid();
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(id))
            .ReturnsAsync(new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999"));
        _unitOfWork.Setup(x => x.Contratacoes.PossuiContratacaoAtivaAsync(id)).ReturnsAsync(true);
        var handler = new RemoverBeneficiarioCommandHandler(_unitOfWork.Object);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new RemoverBeneficiarioCommand(id), CancellationToken.None));
    }
}
