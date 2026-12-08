using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Application.Excecoes;
using ControleDespesas.Domain;
using MediatR;

namespace ControleDespesas.Application.Despesas;

public sealed record ListarMinhasDespesasConsulta(Guid ColaboradorId) : IRequest<IReadOnlyList<DespesaItem>>;

public sealed class ListarMinhasDespesasHandler : IRequestHandler<ListarMinhasDespesasConsulta, IReadOnlyList<DespesaItem>>
{
    private readonly IConsultaDespesas _consulta;

    public ListarMinhasDespesasHandler(IConsultaDespesas consulta) => _consulta = consulta;

    public Task<IReadOnlyList<DespesaItem>> Handle(ListarMinhasDespesasConsulta consulta, CancellationToken cancelamento) =>
        _consulta.ListarPorColaboradorAsync(consulta.ColaboradorId, cancelamento);
}

public sealed record ObterDespesaConsulta(Guid DespesaId, Guid UsuarioId, bool VeTodas) : IRequest<DespesaItem>;

public sealed class ObterDespesaHandler : IRequestHandler<ObterDespesaConsulta, DespesaItem>
{
    private readonly IConsultaDespesas _consulta;

    public ObterDespesaHandler(IConsultaDespesas consulta) => _consulta = consulta;

    public async Task<DespesaItem> Handle(ObterDespesaConsulta consulta, CancellationToken cancelamento)
    {
        var item = await _consulta.ObterItemAsync(consulta.DespesaId, cancelamento)
            ?? throw new NaoEncontradoException("Despesa não encontrada.");
        if (!consulta.VeTodas && item.ColaboradorId != consulta.UsuarioId)
            throw new NaoEncontradoException("Despesa não encontrada.");
        return item;
    }
}

public sealed record ListarPorStatusConsulta(StatusDespesa Status) : IRequest<IReadOnlyList<DespesaItem>>;

public sealed class ListarPorStatusHandler : IRequestHandler<ListarPorStatusConsulta, IReadOnlyList<DespesaItem>>
{
    private readonly IConsultaDespesas _consulta;

    public ListarPorStatusHandler(IConsultaDespesas consulta) => _consulta = consulta;

    public Task<IReadOnlyList<DespesaItem>> Handle(ListarPorStatusConsulta consulta, CancellationToken cancelamento) =>
        _consulta.ListarPorStatusAsync(consulta.Status, cancelamento);
}

public sealed record BaixarComprovanteConsulta(
    Guid DespesaId,
    Guid ComprovanteId,
    Guid UsuarioId,
    bool VeTodas) : IRequest<ArquivoBaixado>;

public sealed class BaixarComprovanteHandler : IRequestHandler<BaixarComprovanteConsulta, ArquivoBaixado>
{
    private readonly IDespesaRepositorio _despesas;
    private readonly IArquivoComprovante _arquivos;

    public BaixarComprovanteHandler(IDespesaRepositorio despesas, IArquivoComprovante arquivos)
    {
        _despesas = despesas;
        _arquivos = arquivos;
    }

    public async Task<ArquivoBaixado> Handle(BaixarComprovanteConsulta consulta, CancellationToken cancelamento)
    {
        var despesa = await _despesas.ObterAsync(consulta.DespesaId, cancelamento)
            ?? throw new NaoEncontradoException("Despesa não encontrada.");
        if (!consulta.VeTodas && despesa.ColaboradorId != consulta.UsuarioId)
            throw new NaoEncontradoException("Despesa não encontrada.");

        var comprovante = despesa.Comprovantes.FirstOrDefault(c => c.Id == consulta.ComprovanteId)
            ?? throw new NaoEncontradoException("Comprovante não encontrado.");
        var conteudo = await _arquivos.AbrirAsync(comprovante.Caminho, cancelamento);
        return new ArquivoBaixado(conteudo, comprovante.NomeArquivo, comprovante.TipoConteudo);
    }
}

public sealed record ListarCategoriasConsulta : IRequest<IReadOnlyList<CategoriaItem>>;

public sealed class ListarCategoriasHandler : IRequestHandler<ListarCategoriasConsulta, IReadOnlyList<CategoriaItem>>
{
    private readonly ICategoriaRepositorio _categorias;

    public ListarCategoriasHandler(ICategoriaRepositorio categorias) => _categorias = categorias;

    public Task<IReadOnlyList<CategoriaItem>> Handle(ListarCategoriasConsulta consulta, CancellationToken cancelamento) =>
        _categorias.ListarAsync(cancelamento);
}

public sealed record RelatorioPorCategoriaConsulta(DateOnly Inicio, DateOnly Fim) : IRequest<IReadOnlyList<TotalCategoria>>;

public sealed class RelatorioPorCategoriaHandler : IRequestHandler<RelatorioPorCategoriaConsulta, IReadOnlyList<TotalCategoria>>
{
    private readonly IRelatorioDespesas _relatorio;

    public RelatorioPorCategoriaHandler(IRelatorioDespesas relatorio) => _relatorio = relatorio;

    public Task<IReadOnlyList<TotalCategoria>> Handle(RelatorioPorCategoriaConsulta consulta, CancellationToken cancelamento)
    {
        if (consulta.Fim < consulta.Inicio)
            throw new RegraDespesaException("O fim do período precisa ser igual ou posterior ao início.");
        return _relatorio.SomarPorCategoriaAsync(consulta.Inicio, consulta.Fim, cancelamento);
    }
}
