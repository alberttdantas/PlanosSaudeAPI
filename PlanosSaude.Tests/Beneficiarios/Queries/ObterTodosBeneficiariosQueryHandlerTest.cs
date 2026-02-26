using AutoMapper;
using Moq;
using PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterTodosBeneficiarios;
using PlanosSaude.Application.Mapeadores;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Tests.Beneficiarios.Queries;

public class ObterTodosBeneficiariosQueryHandlerTest
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly IMapper _mapper;

    public ObterTodosBeneficiariosQueryHandlerTest()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<BeneficiarioProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task ObterTodosBeneficiarios_Sucesso()
    {
        // arrange
        var lista = new List<Beneficiario>
    {
        new("Teste", "05651285580", new DateTime(1990, 1, 1), "teste@teste.com", "79999999999"),
        new("Teste2", "52998224725", new DateTime(1985, 5, 5), "teste2@teste.com", "79999999998")
    };
        _unitOfWork.Setup(x => x.Beneficiarios.ObterTodosBeneficiariosAsync()).ReturnsAsync(lista);
        var handler = new ObterTodosBeneficiariosQueryHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(new ObterTodosBeneficiariosQuery(), CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count());
    }

    [Fact]
    public async Task ObterTodosBeneficiarios_ListaVazia_Sucesso()
    {
        // arrange
        _unitOfWork.Setup(x => x.Beneficiarios.ObterTodosBeneficiariosAsync()).ReturnsAsync(new List<Beneficiario>());
        var handler = new ObterTodosBeneficiariosQueryHandler(_unitOfWork.Object, _mapper);

        // act
        var resultado = await handler.Handle(new ObterTodosBeneficiariosQuery(), CancellationToken.None);

        // assert
        Assert.NotNull(resultado);
        Assert.Empty(resultado);
    }
}
