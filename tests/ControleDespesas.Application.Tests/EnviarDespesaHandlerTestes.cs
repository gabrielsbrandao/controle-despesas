using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Application.Despesas;
using ControleDespesas.Application.Mensagens;
using ControleDespesas.Domain;
using Moq;

namespace ControleDespesas.Application.Tests;

public class EnviarDespesaHandlerTestes
{
    private readonly Mock<IDespesaRepositorio> _despesas = new();
    private readonly Mock<ICategoriaRepositorio> _categorias = new();
    private readonly Mock<IUnidadeDeTrabalho> _unidade = new();
    private readonly Mock<IPublicadorEventos> _publicador = new();
    private readonly Mock<IRelogio> _relogio = new();

    public EnviarDespesaHandlerTestes()
    {
        _relogio.Setup(r => r.Agora()).Returns(new DateTimeOffset(2026, 12, 8, 15, 0, 0, TimeSpan.Zero));
        _categorias.Setup(c => c.NomesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, string>());
    }

    [Fact]
    public async Task Publica_evento_depois_de_gravar_o_envio()
    {
        var despesa = RascunhoComComprovante();
        _despesas.Setup(r => r.ObterAsync(despesa.Id, It.IsAny<CancellationToken>())).ReturnsAsync(despesa);
        var handler = Handler();

        var item = await handler.Handle(new EnviarDespesaCommand(despesa.Id, despesa.ColaboradorId), CancellationToken.None);

        Assert.Equal(StatusDespesa.Enviada, item.Status);
        _unidade.Verify(u => u.SalvarAsync(It.IsAny<CancellationToken>()), Times.Once);
        _publicador.Verify(
            p => p.PublicarAsync(It.Is<DespesaEnviada>(e => e.DespesaId == despesa.Id), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Nao_publica_quando_a_regra_falha()
    {
        var despesa = Despesa.Criar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Almoço",
            30,
            new DateOnly(2026, 12, 8),
            new DateOnly(2026, 12, 8),
            DateTimeOffset.UnixEpoch);
        _despesas.Setup(r => r.ObterAsync(despesa.Id, It.IsAny<CancellationToken>())).ReturnsAsync(despesa);
        var handler = Handler();

        await Assert.ThrowsAsync<RegraDespesaException>(() =>
            handler.Handle(new EnviarDespesaCommand(despesa.Id, despesa.ColaboradorId), CancellationToken.None));

        _publicador.Verify(
            p => p.PublicarAsync(It.IsAny<DespesaEnviada>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private EnviarDespesaHandler Handler() =>
        new(_despesas.Object, _categorias.Object, _unidade.Object, _publicador.Object, _relogio.Object);

    private static Despesa RascunhoComComprovante()
    {
        var despesa = Despesa.Criar(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Táxi",
            40,
            new DateOnly(2026, 12, 8),
            new DateOnly(2026, 12, 8),
            DateTimeOffset.UnixEpoch);
        despesa.Anexar(new Comprovante(Guid.NewGuid(), despesa.Id, "nota.pdf", "nota.pdf", "application/pdf", DateTimeOffset.UnixEpoch));
        return despesa;
    }
}
