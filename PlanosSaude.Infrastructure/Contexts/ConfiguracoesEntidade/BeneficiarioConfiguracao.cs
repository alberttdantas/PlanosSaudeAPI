using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlanosSaude.Domain.Entidades;

namespace PlanosSaude.Infrastructure.Contexts.ConfiguracoesEntidade;

public class BeneficiarioConfiguracao : IEntityTypeConfiguration<Beneficiario>
{
    public void Configure(EntityTypeBuilder<Beneficiario> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nome).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Cpf).IsRequired().HasMaxLength(11);
        builder.Property(x => x.DataNascimento).IsRequired();
        builder.Property(x => x.Email).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Ativo).IsRequired();
        builder.Property(x => x.CriadoEm).IsRequired();
    }
}