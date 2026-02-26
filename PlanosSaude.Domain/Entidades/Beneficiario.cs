using PlanosSaude.Domain.Entidades.Base;

namespace PlanosSaude.Domain.Entidades;

public class Beneficiario : EntidadeBase
{
    public string Nome { get; private set; } = string.Empty;
    public string Cpf { get; private set; } = string.Empty;
    public DateTime DataNascimento { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string Telefone { get; private set; } = string.Empty;
    public bool Ativo { get; private set; } = true;

    public Beneficiario(string nome, string cpf, DateTime dataNascimento, string email, string telefone)
    {
        Nome = nome;
        Cpf = cpf;
        DataNascimento = dataNascimento;
        Email = email;
        Telefone = telefone;
    }

    public void Atualizar(string nome, string email, string telefone)
    {
        Nome = nome;
        Email = email;
        Telefone = telefone;
    }

    public void Inativar() => Ativo = false;
}