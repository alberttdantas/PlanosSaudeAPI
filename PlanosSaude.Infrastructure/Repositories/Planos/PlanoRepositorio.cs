using Microsoft.EntityFrameworkCore;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;
using PlanosSaude.Infrastructure.Contexts;

namespace PlanosSaude.Infrastructure.Repositories.Planos;

public class PlanoRepositorio(AppDbContext context) : IPlanoRepositorio
{
    public async Task<Plano?> ObterPorIdAsync(Guid id) =>
        await context.Planos.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Plano?> ObterPorCodigoAsync(string codigo) =>
        await context.Planos.FirstOrDefaultAsync(x => x.Codigo == codigo);

    public async Task<IEnumerable<Plano>> ObterTodosPlanosAsync() =>
        await context.Planos.AsNoTracking().OrderBy(x => x.Nome).ToListAsync();

    public async Task AdicionarAsync(Plano plano) =>
        await context.Planos.AddAsync(plano);
}
