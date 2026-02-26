using Microsoft.EntityFrameworkCore;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Enums;
using PlanosSaude.Domain.Interfaces;
using PlanosSaude.Infrastructure.Contexts;

namespace PlanosSaude.Infrastructure.Repositories.Contratacoes;

public class ContratacaoRepositorio(AppDbContext context) : IContratacaoRepositorio
{
    public async Task<Contratacao?> ObterPorIdAsync(Guid id) =>
        await context.Contratacoes.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IEnumerable<Contratacao>> ObterTodosBeneficiariosAsync(Guid beneficiarioId) =>
        await context.Contratacoes.AsNoTracking().Where(x => x.BeneficiarioId == beneficiarioId).OrderByDescending(x => x.CriadoEm).ToListAsync();

    public async Task<bool> PossuiContratacaoAtivaAsync(Guid beneficiarioId) =>
        await context.Contratacoes.AnyAsync(x => x.BeneficiarioId == beneficiarioId && x.Status == StatusContratacao.Ativo);

    public async Task AdicionarAsync(Contratacao contratacao) =>
        await context.Contratacoes.AddAsync(contratacao);

    public void Atualizar(Contratacao contratacao) =>
        context.Contratacoes.Update(contratacao);
}