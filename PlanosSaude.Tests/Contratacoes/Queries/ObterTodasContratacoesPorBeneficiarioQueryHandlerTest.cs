using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Contratacoes.Queries.ObterTodasContratacoesPorBeneficiario;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Enums;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Contratacoes.Queries;

public class ObterTodasContratacoesPorBeneficiarioQueryHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public ObterTodasContratacoesPorBeneficiarioQueryHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<ContratacaoProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task ObterTodasContratacoesPorBeneficiario_Sucesso()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        var plano = new Plano("Plano Teste", "TST-001", 100m, Cobertura.Ambulatorial);
        var lista = new List<Contratacao> { new(beneficiario.Id, plano.Id, DateTime.UtcNow.Date) };

        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(beneficiario.Id)).ReturnsAsync(beneficiario);
        _unitOfWork.Setup(x => x.Contratacoes.ObterTodosBeneficiariosAsync(beneficiario.Id)).ReturnsAsync(lista);
        _unitOfWork.Setup(x => x.Planos.ObterPorIdAsync(plano.Id)).ReturnsAsync(plano);

        var handler = new ObterTodasContratacoesPorBeneficiarioQueryHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(new ObterTodasContratacoesPorBeneficiarioQuery(beneficiario.Id), CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        Assert.Single(resultado);
    }

    [Fact]
    public async Task ObterTodasContratacoesPorBeneficiario_BeneficiarioNaoEncontrado_Falha()
    {
        // arrange
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Beneficiario?)null);
        var handler = new ObterTodasContratacoesPorBeneficiarioQueryHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(new ObterTodasContratacoesPorBeneficiarioQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
