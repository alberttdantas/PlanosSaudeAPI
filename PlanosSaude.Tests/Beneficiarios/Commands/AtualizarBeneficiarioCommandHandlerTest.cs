using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.AtualizarBeneficiario;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Beneficiarios.Commands;

public class AtualizarBeneficiarioCommandHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public AtualizarBeneficiarioCommandHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<BeneficiarioProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task AtualizarBeneficiario_Sucesso()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        var comando = new AtualizarBeneficiarioCommand(beneficiario.Id, "Nome Atualizado", "novo@teste.com", "78888888888");
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(beneficiario);
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorEmailAsync(It.IsAny<string>())).ReturnsAsync((Beneficiario?)null);
        var handler = new AtualizarBeneficiarioCommandHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(comando, CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        _unitOfWork.Verify(x => x.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task AtualizarBeneficiario_NaoEncontrado_Falha()
    {
        // arrange
        var comando = new AtualizarBeneficiarioCommand(Guid.NewGuid(), "Nome", "email@teste.com", "79999999999");
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Beneficiario?)null);
        var handler = new AtualizarBeneficiarioCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(comando, CancellationToken.None));
    }

    [Fact]
    public async Task AtualizarBeneficiario_EmailJaCadastrado_Falha()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        var comando = new AtualizarBeneficiarioCommand(beneficiario.Id, "Nome Atualizado", "novo@teste.com", "78888888888");
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(beneficiario);
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(new Beneficiario("Outro", "12345678900", new DateTime(1990, 1, 1), "novo@teste.com", "79999999999"));
        var handler = new AtualizarBeneficiarioCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }
}
