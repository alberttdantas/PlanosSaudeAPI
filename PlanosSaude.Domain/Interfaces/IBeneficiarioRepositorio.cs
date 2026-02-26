using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Domain.Interfaces;

public interface IBeneficiarioRepositorio
{
    Task<Beneficiario?> ObterPorIdAsync(Guid id);
    Task<Beneficiario?> ObterPorCpfAsync(string cpf);
    Task<Beneficiario?> ObterPorEmailAsync(string email);
    Task<IEnumerable<Beneficiario>> ObterTodosBeneficiariosAsync();
    Task AdicionarAsync(Beneficiario beneficiario);
    void Atualizar(Beneficiario beneficiario);
}