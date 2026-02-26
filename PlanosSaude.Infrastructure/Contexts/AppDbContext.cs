using Microsoft.EntityFrameworkCore;
using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Infrastructure.Contexts;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Beneficiario> Beneficiarios => Set<Beneficiario>();
    public DbSet<Plano> Planos => Set<Plano>();
    public DbSet<Contratacao> Contratacoes => Set<Contratacao>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.EnableDetailedErrors();
    }
}