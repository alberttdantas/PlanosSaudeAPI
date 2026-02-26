using AutoMapper;
using MediatR;
using PlanosSaude.Application.Funcionalidades.Beneficiarios;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.AtualizarBeneficiario;

public class AtualizarBeneficiarioCommandHandler : IRequestHandler<AtualizarBeneficiarioCommand, BeneficiarioDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AtualizarBeneficiarioCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BeneficiarioDto> Handle(AtualizarBeneficiarioCommand request, CancellationToken cancellationToken)
    {
        var beneficiario = await _unitOfWork.Beneficiarios.ObterPorIdAsync(request.Id);
        if (beneficiario is null)
            throw new KeyNotFoundException("Beneficiário não encontrado.");

        var emailExiste = await _unitOfWork.Beneficiarios.ObterPorEmailAsync(request.Email);
        if (emailExiste is not null && emailExiste.Id != request.Id)
            throw new InvalidOperationException("E-mail já está em uso.");

        beneficiario.Atualizar(request.Nome, request.Email, request.Telefone);
        _unitOfWork.Beneficiarios.Atualizar(beneficiario);
        await _unitOfWork.SalvarAlteracoesAsync();

        return _mapper.Map<BeneficiarioDto>(beneficiario);
    }
}
