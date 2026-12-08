namespace ControleDespesas.Application.Mensagens;

public sealed record DespesaEnviada(
    Guid DespesaId,
    Guid ColaboradorId,
    decimal Valor,
    DateTimeOffset Quando);
