using System.Text;
using System.Text.Json;
using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Application.Mensagens;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace ControleDespesas.Infrastructure.Mensageria;

public sealed class RabbitOpcoes
{
    public bool Habilitado { get; init; }
    public string Host { get; init; } = "localhost";
    public int Porta { get; init; } = 5672;
    public string Usuario { get; init; } = "guest";
    public string Senha { get; init; } = "guest";
    public string Fila { get; init; } = "despesas.enviadas";
}

public sealed class PublicadorNulo : IPublicadorEventos
{
    public Task PublicarAsync(DespesaEnviada evento, CancellationToken cancelamento) => Task.CompletedTask;
}

public sealed class PublicadorRabbitMq : IPublicadorEventos, IDisposable
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly RabbitOpcoes _opcoes;
    private readonly ILogger<PublicadorRabbitMq> _logger;
    private readonly object _trava = new();
    private IConnection? _conexao;
    private IModel? _canal;

    public PublicadorRabbitMq(RabbitOpcoes opcoes, ILogger<PublicadorRabbitMq> logger)
    {
        _opcoes = opcoes;
        _logger = logger;
    }

    public Task PublicarAsync(DespesaEnviada evento, CancellationToken cancelamento)
    {
        try
        {
            var canal = Canal();
            var corpo = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evento, Json));
            canal.BasicPublish(exchange: "", routingKey: _opcoes.Fila, basicProperties: null, body: corpo);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Não foi possível publicar a despesa {DespesaId}. O envio ficou gravado e o evento pode ser reprocessado.",
                evento.DespesaId);
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _canal?.Dispose();
        _conexao?.Dispose();
    }

    private IModel Canal()
    {
        if (_canal is { IsOpen: true })
            return _canal;

        lock (_trava)
        {
            if (_canal is { IsOpen: true })
                return _canal;

            var fabrica = new ConnectionFactory
            {
                HostName = _opcoes.Host,
                Port = _opcoes.Porta,
                UserName = _opcoes.Usuario,
                Password = _opcoes.Senha
            };
            _conexao = fabrica.CreateConnection();
            _canal = _conexao.CreateModel();
            _canal.QueueDeclare(_opcoes.Fila, durable: true, exclusive: false, autoDelete: false);
            return _canal;
        }
    }
}
