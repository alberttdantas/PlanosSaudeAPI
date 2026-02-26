using PlanosSaude.Domain.Entidades.Base;
using PlanosSaude.Domain.Enums;

namespace PlanosSaude.Domain.Entidades;

public class Plano : EntidadeBase
{
    public string Nome { get; private set; } = string.Empty;
    public string Codigo { get; private set; } = string.Empty;
    public decimal CustoMensal { get; private set; }
    public Cobertura Cobertura { get; private set; }

    public Plano(string nome, string codigo, decimal custoMensal, Cobertura cobertura)
    {
        Nome = nome;
        Codigo = codigo;
        CustoMensal = custoMensal;
        Cobertura = cobertura;
    }
}