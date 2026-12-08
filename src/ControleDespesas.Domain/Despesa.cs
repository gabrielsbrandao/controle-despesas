namespace ControleDespesas.Domain;

public sealed class Despesa
{
    private readonly List<Comprovante> _comprovantes = [];

    public Guid Id { get; private set; }
    public Guid ColaboradorId { get; private set; }
    public Guid CategoriaId { get; private set; }
    public string Descricao { get; private set; } = "";
    public decimal Valor { get; private set; }
    public DateOnly DataCompetencia { get; private set; }
    public StatusDespesa Status { get; private set; }
    public DateTimeOffset CriadaEm { get; private set; }
    public string? MotivoRecusa { get; private set; }
    public Guid? AprovadorId { get; private set; }
    public DateTimeOffset? DecididaEm { get; private set; }
    public Guid? PagoPorId { get; private set; }
    public DateTimeOffset? PagaEm { get; private set; }

    public IReadOnlyCollection<Comprovante> Comprovantes => _comprovantes;

    private Despesa()
    {
    }

    public static Despesa Criar(
        Guid colaboradorId,
        Guid categoriaId,
        string descricao,
        decimal valor,
        DateOnly dataCompetencia,
        DateOnly hoje,
        DateTimeOffset agora)
    {
        if (colaboradorId == Guid.Empty)
            throw new RegraDespesaException("A despesa precisa de um colaborador.");
        if (categoriaId == Guid.Empty)
            throw new RegraDespesaException("A despesa precisa de uma categoria.");
        if (string.IsNullOrWhiteSpace(descricao))
            throw new RegraDespesaException("A despesa precisa de uma descrição.");
        if (valor <= 0)
            throw new RegraDespesaException("O valor da despesa precisa ser maior que zero.");
        if (dataCompetencia > hoje)
            throw new RegraDespesaException("A data da despesa não pode ser futura.");

        return new Despesa
        {
            Id = Guid.NewGuid(),
            ColaboradorId = colaboradorId,
            CategoriaId = categoriaId,
            Descricao = descricao.Trim(),
            Valor = decimal.Round(valor, 2, MidpointRounding.AwayFromZero),
            DataCompetencia = dataCompetencia,
            Status = StatusDespesa.Rascunho,
            CriadaEm = agora
        };
    }

    public void Anexar(Comprovante comprovante)
    {
        GarantirRascunho("Só é possível anexar comprovante em um rascunho.");
        if (comprovante.DespesaId != Id)
            throw new RegraDespesaException("O comprovante não pertence a esta despesa.");

        _comprovantes.Add(comprovante);
    }

    public void Enviar()
    {
        GarantirRascunho("Só um rascunho pode ser enviado.");
        if (_comprovantes.Count == 0)
            throw new RegraDespesaException("Anexe um comprovante antes de enviar.");

        Status = StatusDespesa.Enviada;
        MotivoRecusa = null;
    }

    public void Aprovar(Guid aprovadorId, DateTimeOffset agora)
    {
        if (Status != StatusDespesa.Enviada)
            throw new RegraDespesaException("Só uma despesa enviada pode ser aprovada.");
        GarantirDecisor(aprovadorId, "A aprovação precisa de um gestor.");

        Status = StatusDespesa.Aprovada;
        AprovadorId = aprovadorId;
        DecididaEm = agora;
        MotivoRecusa = null;
    }

    public void Recusar(Guid aprovadorId, string motivo, DateTimeOffset agora)
    {
        if (Status != StatusDespesa.Enviada)
            throw new RegraDespesaException("Só uma despesa enviada pode ser recusada.");
        GarantirDecisor(aprovadorId, "A recusa precisa de um gestor.");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new RegraDespesaException("Informe o motivo da recusa.");

        Status = StatusDespesa.Recusada;
        AprovadorId = aprovadorId;
        DecididaEm = agora;
        MotivoRecusa = motivo.Trim();
    }

    public void Pagar(Guid financeiroId, DateTimeOffset agora)
    {
        if (Status != StatusDespesa.Aprovada)
            throw new RegraDespesaException("Só uma despesa aprovada pode ser paga.");
        if (financeiroId == Guid.Empty)
            throw new RegraDespesaException("O pagamento precisa de um responsável.");

        Status = StatusDespesa.Paga;
        PagoPorId = financeiroId;
        PagaEm = agora;
    }

    private void GarantirRascunho(string mensagem)
    {
        if (Status != StatusDespesa.Rascunho)
            throw new RegraDespesaException(mensagem);
    }

    private void GarantirDecisor(Guid aprovadorId, string mensagemVazio)
    {
        if (aprovadorId == Guid.Empty)
            throw new RegraDespesaException(mensagemVazio);
        if (aprovadorId == ColaboradorId)
            throw new RegraDespesaException("O colaborador não decide a própria despesa.");
    }
}
