using ControleDespesas.Domain;

namespace ControleDespesas.Domain.Tests;

public class DespesaTestes
{
    private static readonly Guid Colaborador = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid Gestor = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private static readonly DateOnly Hoje = new(2026, 12, 8);
    private static readonly DateTimeOffset Agora = new(2026, 12, 8, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Criar_rejeita_valor_que_nao_e_positivo()
    {
        var erro = Assert.Throws<RegraDespesaException>(() =>
            Despesa.Criar(Colaborador, Guid.NewGuid(), "Táxi", 0, Hoje, Hoje, Agora));

        Assert.Equal("O valor da despesa precisa ser maior que zero.", erro.Message);
    }

    [Fact]
    public void Enviar_exige_comprovante()
    {
        var despesa = Nova();

        var erro = Assert.Throws<RegraDespesaException>(despesa.Enviar);

        Assert.Equal("Anexe um comprovante antes de enviar.", erro.Message);
    }

    [Fact]
    public void Colaborador_nao_aprova_a_propria_despesa()
    {
        var despesa = Enviada();

        var erro = Assert.Throws<RegraDespesaException>(() => despesa.Aprovar(Colaborador, Agora));

        Assert.Equal("O colaborador não decide a própria despesa.", erro.Message);
    }

    [Fact]
    public void Fluxo_feliz_termina_paga()
    {
        var despesa = Enviada();

        despesa.Aprovar(Gestor, Agora);
        despesa.Pagar(Guid.NewGuid(), Agora);

        Assert.Equal(StatusDespesa.Paga, despesa.Status);
    }

    [Fact]
    public void Pagar_antes_de_aprovar_falha()
    {
        var despesa = Enviada();

        Assert.Throws<RegraDespesaException>(() => despesa.Pagar(Guid.NewGuid(), Agora));
    }

    [Fact]
    public void Recusar_exige_motivo()
    {
        var despesa = Enviada();

        var erro = Assert.Throws<RegraDespesaException>(() => despesa.Recusar(Gestor, "  ", Agora));

        Assert.Equal("Informe o motivo da recusa.", erro.Message);
    }

    private static Despesa Nova() =>
        Despesa.Criar(Colaborador, Guid.NewGuid(), "Táxi até o cliente", 48.9m, Hoje, Hoje, Agora);

    private static Despesa Enviada()
    {
        var despesa = Nova();
        despesa.Anexar(new Comprovante(Guid.NewGuid(), despesa.Id, "nota.pdf", "nota.pdf", "application/pdf", Agora));
        despesa.Enviar();
        return despesa;
    }
}
