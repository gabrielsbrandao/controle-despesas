using ControleDespesas.Application.Abstracoes;

namespace ControleDespesas.Infrastructure.Tempo;

public sealed class RelogioSistema : IRelogio
{
    public DateTimeOffset Agora() => DateTimeOffset.UtcNow;
}
