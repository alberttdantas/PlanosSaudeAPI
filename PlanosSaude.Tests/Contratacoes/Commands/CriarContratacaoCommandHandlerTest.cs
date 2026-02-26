using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Contratacoes.Commands.CriarContratacao;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Enums;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Contratacoes.Commands;

public class CriarContratacaoCommandHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public CriarContratacaoCommandHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<ContratacaoProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task CriarContratacao_Sucesso()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        var plano = new Plano("Plano Teste", "TST-001", 100m, Cobertura.Ambulatorial);
        var comando = new CriarContratacaoCommand(beneficiario.Id, plano.Id, DateTime.UtcNow.Date);

        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(beneficiario.Id)).ReturnsAsync(beneficiario);
        _unitOfWork.Setup(x => x.Contratacoes.PossuiContratacaoAtivaAsync(beneficiario.Id)).ReturnsAsync(false);
        _unitOfWork.Setup(x => x.Planos.ObterPorIdAsync(plano.Id)).ReturnsAsync(plano);

        var handler = new CriarContratacaoCommandHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(comando, CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        _unitOfWork.Verify(x => x.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task CriarContratacao_BeneficiarioMenorDeIdade_Falha()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", DateTime.UtcNow.AddYears(-17), "teste@teste.com", "79999999999");
        var comando = new CriarContratacaoCommand(beneficiario.Id, Guid.NewGuid(), DateTime.UtcNow.Date);

        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(beneficiario.Id)).ReturnsAsync(beneficiario);
        _unitOfWork.Setup(x => x.Contratacoes.PossuiContratacaoAtivaAsync(beneficiario.Id)).ReturnsAsync(false);

        var handler = new CriarContratacaoCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }

    [Fact]
    public async Task CriarContratacao_JaPossuiContratacaoAtiva_Falha()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        var comando = new CriarContratacaoCommand(beneficiario.Id, Guid.NewGuid(), DateTime.UtcNow.Date);

        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(beneficiario.Id)).ReturnsAsync(beneficiario);
        _unitOfWork.Setup(x => x.Contratacoes.PossuiContratacaoAtivaAsync(beneficiario.Id)).ReturnsAsync(true);

        var handler = new CriarContratacaoCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }

    [Fact]
    public async Task CriarContratacao_DataInicioNoPassado_Falha()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        var comando = new CriarContratacaoCommand(beneficiario.Id, Guid.NewGuid(), DateTime.UtcNow.AddDays(-1));

        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(beneficiario.Id)).ReturnsAsync(beneficiario);
        _unitOfWork.Setup(x => x.Contratacoes.PossuiContratacaoAtivaAsync(beneficiario.Id)).ReturnsAsync(false);

        var handler = new CriarContratacaoCommandHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(comando, CancellationToken.None));
    }
}
