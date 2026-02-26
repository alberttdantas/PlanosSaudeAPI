using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Domain.Interfaces;

public interface IContratacaoRepositorio
{
    Task<Contratacao?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Contratacao>> ObterTodosBeneficiariosAsync(Guid beneficiarioId);
    Task<bool> PossuiContratacaoAtivaAsync(Guid beneficiarioId);
    Task AdicionarAsync(Contratacao contratacao);
    void Atualizar(Contratacao contratacao);
}