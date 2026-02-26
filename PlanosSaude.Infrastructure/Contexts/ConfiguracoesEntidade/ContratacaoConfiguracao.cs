using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Infrastructure.Contexts.ConfiguracoesEntidade;

public class ContratacaoConfiguracao : IEntityTypeConfiguration<Contratacao>
{
    public void Configure(EntityTypeBuilder<Contratacao> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BeneficiarioId).IsRequired();
        builder.Property(x => x.PlanoId).IsRequired();
        builder.Property(x => x.DataInicio).IsRequired();
        builder.Property(x => x.DataFim);
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.CriadoEm).IsRequired();
    }
}