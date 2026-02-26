using PlanosSaude.Domain.Interfaces;
using PlanosSaude.Infrastructure.Contexts;
using PlanosSaude.Infrastructure.Repositories.Beneficiarios;
using PlanosSaude.Infrastructure.Repositories.Contratacoes;
using PlanosSaude.Infrastructure.Repositories.Planos;

namespace PlanosSaude.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private readonly AppDbContext _context = context;

    public IBeneficiarioRepositorio Beneficiarios { get; } = new BeneficiarioRepositorio(context);
    public IPlanoRepositorio Planos { get; } = new PlanoRepositorio(context);
    public IContratacaoRepositorio Contratacoes { get; } = new ContratacaoRepositorio(context);

    public async Task SalvarAlteracoesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
