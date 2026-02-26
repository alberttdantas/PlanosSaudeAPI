using AutoMapper;
using MediatR;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;

namespace PlanosSaude.Application.Funcionalidades.Beneficiarios.Commands.CriarBeneficiario;

public class CriarBeneficiarioCommandHandler : IRequestHandler<CriarBeneficiarioCommand, BeneficiarioDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CriarBeneficiarioCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BeneficiarioDto> Handle(CriarBeneficiarioCommand request, CancellationToken cancellationToken)
    {
        var cpfNormalizado = new string(request.Cpf.Where(char.IsDigit).ToArray());

        var cpfExiste = await _unitOfWork.Beneficiarios.ObterPorCpfAsync(cpfNormalizado);
        if (cpfExiste is not null)
            throw new InvalidOperationException("CPF já cadastrado.");

        var emailExiste = await _unitOfWork.Beneficiarios.ObterPorEmailAsync(request.Email);
        if (emailExiste is not null)
            throw new InvalidOperationException("E-mail já cadastrado.");

        var beneficiario = new Beneficiario(request.Nome, cpfNormalizado, request.DataNascimento, request.Email, request.Telefone);

        await _unitOfWork.Beneficiarios.AdicionarAsync(beneficiario);
        await _unitOfWork.SalvarAlteracoesAsync();

        return _mapper.Map<BeneficiarioDto>(beneficiario);
    }
}
