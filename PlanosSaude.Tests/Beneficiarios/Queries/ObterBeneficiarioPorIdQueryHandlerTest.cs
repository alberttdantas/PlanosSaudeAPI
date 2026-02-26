using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterBeneficiarioPorId;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Beneficiarios.Queries;

public class ObterBeneficiarioPorIdQueryHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public ObterBeneficiarioPorIdQueryHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<BeneficiarioProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task ObterBeneficiarioPorId_Sucesso()
    {
        // arrange
        var beneficiario = new Beneficiario("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999");
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(beneficiario.Id)).ReturnsAsync(beneficiario);
        var handler = new ObterBeneficiarioPorIdQueryHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(new ObterBeneficiarioPorIdQuery(beneficiario.Id), CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        Assert.Equal(beneficiario.Id, resultado.Id);
    }

    [Fact]
    public async Task ObterBeneficiarioPorId_NaoEncontrado_Falha()
    {
        // arrange
        _unitOfWork.Setup(x => x.Beneficiarios.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Beneficiario?)null);
        var handler = new ObterBeneficiarioPorIdQueryHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(new ObterBeneficiarioPorIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
