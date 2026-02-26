using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.CriarBeneficiario;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Beneficiarios.Commands;

public class CriarBeneficiarioCommandHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public CriarBeneficiarioCommandHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<BeneficiarioProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task CriarBeneficiario_Sucesso()
    {
        // arrange
        var comando = new CriarBeneficiarioCommand("Teste", "056.512.855-80", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorCpfAsync(It.IsAny<string>())).ReturnsAsync((Beneficiario?)null);
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorEmailAsync(It.IsAny<string>())).ReturnsAsync((Beneficiario?)null);
        var handler = new CriarBeneficiarioCommandHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(comando, CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        _unitOfWork.Verify(x => x.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task CriarBeneficiario_CpfJaCadastrado_Falha()
    {
        // arrange
        var comando = new CriarBeneficiarioCommand("Teste", "056.512.855-80", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorCpfAsync(It.IsAny<string>()))
            .ReturnsAsync(new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "outro@teste.com", "79999999999"));
        var handler = new CriarBeneficiarioCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }

    [Fact]
    public async Task CriarBeneficiario_EmailJaCadastrado_Falha()
    {
        // arrange
        var comando = new CriarBeneficiarioCommand("Teste", "056.512.855-80", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorCpfAsync(It.IsAny<string>())).ReturnsAsync((Beneficiario?)null);
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999"));
        var handler = new CriarBeneficiarioCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }
}
