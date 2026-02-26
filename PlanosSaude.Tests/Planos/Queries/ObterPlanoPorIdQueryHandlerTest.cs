using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterPlanoPorId;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Enums;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Planos.Queries;

public class ObterPlanoPorIdQueryHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public ObterPlanoPorIdQueryHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PlanoProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task ObterPlanoPorId_Sucesso()
    {
        // arrange
        var plano = new Plano("Plano Teste", "TST-001", 100m, Cobertura.Ambulatorial);
        _unitOfWork.Setup(x => x.Planos.ObterPorIdAsync(plano.Id)).ReturnsAsync(plano);
        var handler = new ObterPlanoPorIdQueryHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(new ObterPlanoPorIdQuery(plano.Id), CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        Assert.Equal(plano.Id, resultado.Id);
    }

    [Fact]
    public async Task ObterPlanoPorId_NaoEncontrado_Falha()
    {
        // arrange
        _unitOfWork.Setup(x => x.Planos.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Plano?)null);
        var handler = new ObterPlanoPorIdQueryHandler(_unitOfWork.Object, _mapper);

        // act & assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(new ObterPlanoPorIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
