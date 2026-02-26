using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterTodosPlanos;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Enums;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Planos.Queries;

public class ObterTodosPlanosQueryHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public ObterTodosPlanosQueryHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PlanoProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task ObterTodosPlanos_Sucesso()
    {
        // arrange
        var lista = new List<Plano>
    {
        new("Plano Teste", "TST-001", 100m, Cobertura.Ambulatorial),
        new("Plano Teste 2", "TST-002", 200m, Cobertura.Hospitalar)
    };
        _unitOfWork.Setup(x => x.Planos.ObterTodosPlanosAsync()).ReturnsAsync(lista);
        var handler = new ObterTodosPlanosQueryHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(new ObterTodosPlanosQuery(), CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count());
    }

    [Fact]
    public async Task ObterTodosPlanos_ListaVazia_Sucesso()
    {
        // arrange
        _unitOfWork.Setup(x => x.Planos.ObterTodosPlanosAsync()).ReturnsAsync(new List<Plano>());
        var handler = new ObterTodosPlanosQueryHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(new ObterTodosPlanosQuery(), CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        Assert.Empty(resultado);
    }
}
