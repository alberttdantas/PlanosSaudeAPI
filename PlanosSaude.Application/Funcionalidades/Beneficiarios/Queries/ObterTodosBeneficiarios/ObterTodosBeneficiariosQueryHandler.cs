using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterTodosBeneficiarios;

public class ObterTodosBeneficiariosQueryHandler : IRequestHandler<ObterTodosBeneficiariosQuery, IEnumerable<BeneficiarioDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObterTodosBeneficiariosQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BeneficiarioDto>> Handle(ObterTodosBeneficiariosQuery request, CancellationToken cancellationToken)
    {
        var beneficiarios = await _unitOfWork.Beneficiarios.ObterTodosBeneficiariosAsync();
        return _mapper.Map<IEnumerable<BeneficiarioDto>>(beneficiarios);
    }
}
