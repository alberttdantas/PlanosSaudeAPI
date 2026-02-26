namespace PlanosSaude.Domain.Entidades.Base;

public abstract class EntidadeBase
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;
}