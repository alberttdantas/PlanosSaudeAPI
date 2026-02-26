namespace PlanosSaude.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBeneficiarioRepositorio Beneficiarios { get; }
    IPlanoRepositorio Planos { get; }
    IContratacaoRepositorio Contratacoes { get; }
    Task SalvarAlteracoesAsync();
}