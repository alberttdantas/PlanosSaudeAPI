using AutoMapper;
using PlanosSaude.Application.Funcionalidades.Beneficiarios;
using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Application.Mapeadores;

public class BeneficiarioProfile : Profile
{
    public BeneficiarioProfile()
    {
        CreateMap<Beneficiario, BeneficiarioDto>();
    }
}