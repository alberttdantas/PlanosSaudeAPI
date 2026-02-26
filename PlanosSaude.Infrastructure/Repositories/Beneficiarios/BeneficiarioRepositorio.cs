using Microsoft.EntityFrameworkCore;
using PlanosSaude.Domain.Entidades;
using PlanosSaude.Domain.Interfaces;
using PlanosSaude.Infrastructure.Contexts;

namespace PlanosSaude.Infrastructure.Repositories.Beneficiarios;

public class BeneficiarioRepositorio(AppDbContext context) : IBeneficiarioRepositorio
{
    public async Task<Beneficiario?> ObterPorIdAsync(Guid id) =>
        await context.Beneficiarios.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Beneficiario?> ObterPorCpfAsync(string cpf) =>
        await context.Beneficiarios.FirstOrDefaultAsync(x => x.Cpf == cpf);

    public async Task<Beneficiario?> ObterPorEmailAsync(string email) =>
        await context.Beneficiarios.FirstOrDefaultAsync(x => x.Email == email);

    public async Task<IEnumerable<Beneficiario>> ObterTodosBeneficiariosAsync() =>
        await context.Beneficiarios.AsNoTracking().OrderBy(x => x.Nome).ToListAsync();

    public async Task AdicionarAsync(Beneficiario beneficiario) =>
        await context.Beneficiarios.AddAsync(beneficiario);

    public void Atualizar(Beneficiario beneficiario) =>
        context.Beneficiarios.Update(beneficiario);
}