using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Domain.Interfaces;

public interface IPlanoRepositorio
{
    Task<Plano?> ObterPorIdAsync(Guid id);
    Task<Plano?> ObterPorCodigoAsync(string codigo);
    Task<IEnumerable<Plano>> ObterTodosPlanosAsync();
    Task AdicionarAsync(Plano plano);
}