using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Infrastructure.Contexts.ConfiguracoesEntidade;

public class PlanoConfiguracao : IEntityTypeConfiguration<Plano>
{
    public void Configure(EntityTypeBuilder<Plano> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nome).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Codigo).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Cobertura).IsRequired();
        builder.Property(x => x.CriadoEm).IsRequired();
    }
}