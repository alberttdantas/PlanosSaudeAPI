using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Planos.Queries.ObterTodosPlanos;

public class ObterTodosPlanosQueryHandler : IRequestHandler<ObterTodosPlanosQuery, IEnumerable<PlanoDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObterTodosPlanosQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PlanoDto>> Handle(ObterTodosPlanosQuery request, CancellationToken cancellationToken)
    {
        var planos = await _unitOfWork.Planos.ObterTodosPlanosAsync();
        return _mapper.Map<IEnumerable<PlanoDto>>(planos);
    }
}