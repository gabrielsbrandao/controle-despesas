using ControleDespesas.Application.Despesas;
using ControleDespesas.Application.Mensagens;
using ControleDespesas.Domain;

namespace ControleDespesas.Application.Abstracoes;

public interface IRelogio
{
    DateTimeOffset Agora();
}

public interface IUnidadeDeTrabalho
{
    Task SalvarAsync(CancellationToken cancelamento);
}

public interface IDespesaRepositorio
{
    Task AdicionarAsync(Despesa despesa, CancellationToken cancelamento);
    Task<Despesa?> ObterAsync(Guid id, CancellationToken cancelamento);
}

public interface IConsultaDespesas
{
    Task<IReadOnlyList<DespesaItem>> ListarPorColaboradorAsync(Guid colaboradorId, CancellationToken cancelamento);
    Task<DespesaItem?> ObterItemAsync(Guid id, CancellationToken cancelamento);
    Task<IReadOnlyList<DespesaItem>> ListarPorStatusAsync(StatusDespesa status, CancellationToken cancelamento);
}

public interface ICategoriaRepositorio
{
    Task<bool> ExisteAsync(Guid id, CancellationToken cancelamento);
    Task<IReadOnlyList<CategoriaItem>> ListarAsync(CancellationToken cancelamento);
    Task<IReadOnlyDictionary<Guid, string>> NomesAsync(CancellationToken cancelamento);
}

public interface IArquivoComprovante
{
    Task<string> SalvarAsync(Guid despesaId, string nomeArquivo, Stream conteudo, CancellationToken cancelamento);
    Task<Stream> AbrirAsync(string caminho, CancellationToken cancelamento);
}

public interface IPublicadorEventos
{
    Task PublicarAsync(DespesaEnviada evento, CancellationToken cancelamento);
}

public interface IRelatorioDespesas
{
    Task<IReadOnlyList<TotalCategoria>> SomarPorCategoriaAsync(
        DateOnly inicio,
        DateOnly fim,
        CancellationToken cancelamento);
}
