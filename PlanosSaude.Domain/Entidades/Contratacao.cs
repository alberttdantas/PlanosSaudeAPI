using PlanosSaude.Domain.Entidades.Base;
using PlanosSaude.Domain.Enums;

namespace PlanosSaude.Domain.Entidades;

public class Contratacao : EntidadeBase
{
    public Guid BeneficiarioId { get; private set; }
    public Guid PlanoId { get; private set; }
    public DateTime DataInicio { get; private set; }
    public DateTime? DataFim { get; private set; }
    public StatusContratacao Status { get; private set; } = StatusContratacao.Ativo;

    public Contratacao(Guid beneficiarioId, Guid planoId, DateTime dataInicio)
    {
        BeneficiarioId = beneficiarioId;
        PlanoId = planoId;
        DataInicio = dataInicio;
    }

    public void Cancelar()
    {
        Status = StatusContratacao.Cancelado;
        DataFim = DateTime.UtcNow;
    }
}