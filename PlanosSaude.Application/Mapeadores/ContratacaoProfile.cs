using AutoMapper;
using PlanosSaude.Application.Funcionalidades.Contratacoes;
using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Application.Mapeadores;

public class ContratacaoProfile : Profile
{
    public ContratacaoProfile()
    {
        CreateMap<Contratacao, ContratacaoDto>()
            .ConstructUsing(src => new ContratacaoDto(
                src.Id,
                src.BeneficiarioId,
                string.Empty,
                src.PlanoId,
                string.Empty,
                src.DataInicio,
                src.DataFim,
                src.Status,
                src.CriadoEm
            ));
    }
}