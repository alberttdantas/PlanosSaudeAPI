using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Planos.Commands.CriarPlano;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Enums;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Planos.Commands;

public class CriarPlanoCommandHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public CriarPlanoCommandHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PlanoProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task CriarPlano_Sucesso()
    {
        // arrange
        var comando = new CriarPlanoCommand("Plano Teste", "TST-001", 100m, Cobertura.Ambulatorial);
        _unitOfWork.Setup(x => x.Planos.ObterPorCodigoAsync(It.IsAny<string>())).ReturnsAsync((Plano?)null);
        var handler = new CriarPlanoCommandHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(comando, CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        _unitOfWork.Verify(x => x.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task CriarPlano_CodigoJaCadastrado_Falha()
    {
        // arrange
        var comando = new CriarPlanoCommand("Plano Teste", "TST-001", 100m, Cobertura.Ambulatorial);
        _unitOfWork.Setup(x => x.Planos.ObterPorCodigoAsync(It.IsAny<string>()))
            .ReturnsAsync(new Plano("Plano Existente", "TST-001", 100m, Cobertura.Ambulatorial));
        var handler = new CriarPlanoCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }

    [Fact]
    public async Task CriarPlano_CustoMensalInvalido_Falha()
    {
        // arrange
        var comando = new CriarPlanoCommand("Plano Teste", "TST-001", 0m, Cobertura.Ambulatorial);
        _unitOfWork.Setup(x => x.Planos.ObterPorCodigoAsync(It.IsAny<string>())).ReturnsAsync((Plano?)null);
        var handler = new CriarPlanoCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }
}
