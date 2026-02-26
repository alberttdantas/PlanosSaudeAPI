using AutoMapper;
using PlanosSaude.Application.Funcionalidades.Planos;
using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Application.Mapeadores;

public class PlanoProfile : Profile
{
    public PlanoProfile()
    {
        CreateMap<Plano, PlanoDto>();
    }
}