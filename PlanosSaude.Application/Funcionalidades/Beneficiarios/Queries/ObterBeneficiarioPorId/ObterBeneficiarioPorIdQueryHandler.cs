using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Queries.ObterBeneficiarioPorId;

public class ObterBeneficiarioPorIdQueryHandler : IRequestHandler<ObterBeneficiarioPorIdQuery, BeneficiarioDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ObterBeneficiarioPorIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BeneficiarioDto> Handle(ObterBeneficiarioPorIdQuery request, CancellationToken cancellationToken)
    {
        var beneficiario = await _unitOfWork.Beneficiarios.ObterPorIdAsync(request.Id);
        if (beneficiario is null)
            throw new KeyNotFoundException("Beneficiário não encontrado.");

        return _mapper.Map<BeneficiarioDto>(beneficiario);
    }
}