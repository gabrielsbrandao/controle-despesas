using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Application.Excecoes;
using ControleDespesas.Domain;
using MediatR;

namespace ControleDespesas.Application.Despesas;

public sealed record CriarDespesaCommand(
    Guid ColaboradorId,
    Guid CategoriaId,
    string Descricao,
    decimal Valor,
    DateOnly DataCompetencia) : IRequest<DespesaItem>;

public sealed class CriarDespesaHandler : IRequestHandler<CriarDespesaCommand, DespesaItem>
{
    private readonly IDespesaRepositorio _despesas;
    private readonly ICategoriaRepositorio _categorias;
    private readonly IUnidadeDeTrabalho _unidade;
    private readonly IRelogio _relogio;

    public CriarDespesaHandler(
        IDespesaRepositorio despesas,
        ICategoriaRepositorio categorias,
        IUnidadeDeTrabalho unidade,
        IRelogio relogio)
    {
        _despesas = despesas;
        _categorias = categorias;
        _unidade = unidade;
        _relogio = relogio;
    }

    public async Task<DespesaItem> Handle(CriarDespesaCommand comando, CancellationToken cancelamento)
    {
        if (!await _categorias.ExisteAsync(comando.CategoriaId, cancelamento))
            throw new RegraDespesaException("A categoria informada não existe.");

        var agora = _relogio.Agora();
        var despesa = Despesa.Criar(
            comando.ColaboradorId,
            comando.CategoriaId,
            comando.Descricao,
            comando.Valor,
            comando.DataCompetencia,
            DateOnly.FromDateTime(agora.UtcDateTime),
            agora);

        await _despesas.AdicionarAsync(despesa, cancelamento);
        await _unidade.SalvarAsync(cancelamento);

        var nomes = await _categorias.NomesAsync(cancelamento);
        return DespesaMapeamento.ParaItem(despesa, nomes);
    }
}

public sealed record AnexarComprovanteCommand(
    Guid DespesaId,
    Guid ColaboradorId,
    string NomeArquivo,
    string TipoConteudo,
    Stream Conteudo) : IRequest;

public sealed class AnexarComprovanteHandler : IRequestHandler<AnexarComprovanteCommand>
{
    private static readonly HashSet<string> Extensoes = [".pdf", ".png", ".jpg", ".jpeg", ".webp"];

    private readonly IDespesaRepositorio _despesas;
    private readonly IArquivoComprovante _arquivos;
    private readonly IUnidadeDeTrabalho _unidade;
    private readonly IRelogio _relogio;

    public AnexarComprovanteHandler(
        IDespesaRepositorio despesas,
        IArquivoComprovante arquivos,
        IUnidadeDeTrabalho unidade,
        IRelogio relogio)
    {
        _despesas = despesas;
        _arquivos = arquivos;
        _unidade = unidade;
        _relogio = relogio;
    }

    public async Task Handle(AnexarComprovanteCommand comando, CancellationToken cancelamento)
    {
        var extensao = Path.GetExtension(comando.NomeArquivo).ToLowerInvariant();
        if (!Extensoes.Contains(extensao))
            throw new RegraDespesaException("Envie o comprovante em PDF ou imagem.");
        if (comando.Conteudo.Length == 0)
            throw new RegraDespesaException("O comprovante está vazio.");

        var despesa = await ObterDoColaboradorAsync(comando.DespesaId, comando.ColaboradorId, cancelamento);
        var caminho = await _arquivos.SalvarAsync(despesa.Id, comando.NomeArquivo, comando.Conteudo, cancelamento);
        despesa.Anexar(new Comprovante(
            Guid.NewGuid(),
            despesa.Id,
            Path.GetFileName(comando.NomeArquivo),
            caminho,
            comando.TipoConteudo,
            _relogio.Agora()));
        await _unidade.SalvarAsync(cancelamento);
    }

    private async Task<Despesa> ObterDoColaboradorAsync(Guid despesaId, Guid colaboradorId, CancellationToken cancelamento)
    {
        var despesa = await _despesas.ObterAsync(despesaId, cancelamento)
            ?? throw new NaoEncontradoException("Despesa não encontrada.");
        if (despesa.ColaboradorId != colaboradorId)
            throw new NaoEncontradoException("Despesa não encontrada.");
        return despesa;
    }
}

public sealed record EnviarDespesaCommand(Guid DespesaId, Guid ColaboradorId) : IRequest<DespesaItem>;

public sealed class EnviarDespesaHandler : IRequestHandler<EnviarDespesaCommand, DespesaItem>
{
    private readonly IDespesaRepositorio _despesas;
    private readonly ICategoriaRepositorio _categorias;
    private readonly IUnidadeDeTrabalho _unidade;
    private readonly IPublicadorEventos _publicador;
    private readonly IRelogio _relogio;

    public EnviarDespesaHandler(
        IDespesaRepositorio despesas,
        ICategoriaRepositorio categorias,
        IUnidadeDeTrabalho unidade,
        IPublicadorEventos publicador,
        IRelogio relogio)
    {
        _despesas = despesas;
        _categorias = categorias;
        _unidade = unidade;
        _publicador = publicador;
        _relogio = relogio;
    }

    public async Task<DespesaItem> Handle(EnviarDespesaCommand comando, CancellationToken cancelamento)
    {
        var despesa = await _despesas.ObterAsync(comando.DespesaId, cancelamento)
            ?? throw new NaoEncontradoException("Despesa não encontrada.");
        if (despesa.ColaboradorId != comando.ColaboradorId)
            throw new NaoEncontradoException("Despesa não encontrada.");

        despesa.Enviar();
        await _unidade.SalvarAsync(cancelamento);
        await _publicador.PublicarAsync(
            new Mensagens.DespesaEnviada(despesa.Id, despesa.ColaboradorId, despesa.Valor, _relogio.Agora()),
            cancelamento);

        var nomes = await _categorias.NomesAsync(cancelamento);
        return DespesaMapeamento.ParaItem(despesa, nomes);
    }
}

public sealed record AprovarDespesaCommand(Guid DespesaId, Guid GestorId) : IRequest<DespesaItem>;

public sealed class AprovarDespesaHandler : IRequestHandler<AprovarDespesaCommand, DespesaItem>
{
    private readonly IDespesaRepositorio _despesas;
    private readonly ICategoriaRepositorio _categorias;
    private readonly IUnidadeDeTrabalho _unidade;
    private readonly IRelogio _relogio;

    public AprovarDespesaHandler(
        IDespesaRepositorio despesas,
        ICategoriaRepositorio categorias,
        IUnidadeDeTrabalho unidade,
        IRelogio relogio)
    {
        _despesas = despesas;
        _categorias = categorias;
        _unidade = unidade;
        _relogio = relogio;
    }

    public async Task<DespesaItem> Handle(AprovarDespesaCommand comando, CancellationToken cancelamento)
    {
        var despesa = await _despesas.ObterAsync(comando.DespesaId, cancelamento)
            ?? throw new NaoEncontradoException("Despesa não encontrada.");
        despesa.Aprovar(comando.GestorId, _relogio.Agora());
        await _unidade.SalvarAsync(cancelamento);
        var nomes = await _categorias.NomesAsync(cancelamento);
        return DespesaMapeamento.ParaItem(despesa, nomes);
    }
}

public sealed record RecusarDespesaCommand(Guid DespesaId, Guid GestorId, string Motivo) : IRequest<DespesaItem>;

public sealed class RecusarDespesaHandler : IRequestHandler<RecusarDespesaCommand, DespesaItem>
{
    private readonly IDespesaRepositorio _despesas;
    private readonly ICategoriaRepositorio _categorias;
    private readonly IUnidadeDeTrabalho _unidade;
    private readonly IRelogio _relogio;

    public RecusarDespesaHandler(
        IDespesaRepositorio despesas,
        ICategoriaRepositorio categorias,
        IUnidadeDeTrabalho unidade,
        IRelogio relogio)
    {
        _despesas = despesas;
        _categorias = categorias;
        _unidade = unidade;
        _relogio = relogio;
    }

    public async Task<DespesaItem> Handle(RecusarDespesaCommand comando, CancellationToken cancelamento)
    {
        var despesa = await _despesas.ObterAsync(comando.DespesaId, cancelamento)
            ?? throw new NaoEncontradoException("Despesa não encontrada.");
        despesa.Recusar(comando.GestorId, comando.Motivo, _relogio.Agora());
        await _unidade.SalvarAsync(cancelamento);
        var nomes = await _categorias.NomesAsync(cancelamento);
        return DespesaMapeamento.ParaItem(despesa, nomes);
    }
}

public sealed record PagarDespesaCommand(Guid DespesaId, Guid FinanceiroId) : IRequest<DespesaItem>;

public sealed class PagarDespesaHandler : IRequestHandler<PagarDespesaCommand, DespesaItem>
{
    private readonly IDespesaRepositorio _despesas;
    private readonly ICategoriaRepositorio _categorias;
    private readonly IUnidadeDeTrabalho _unidade;
    private readonly IRelogio _relogio;

    public PagarDespesaHandler(
        IDespesaRepositorio despesas,
        ICategoriaRepositorio categorias,
        IUnidadeDeTrabalho unidade,
        IRelogio relogio)
    {
        _despesas = despesas;
        _categorias = categorias;
        _unidade = unidade;
        _relogio = relogio;
    }

    public async Task<DespesaItem> Handle(PagarDespesaCommand comando, CancellationToken cancelamento)
    {
        var despesa = await _despesas.ObterAsync(comando.DespesaId, cancelamento)
            ?? throw new NaoEncontradoException("Despesa não encontrada.");
        despesa.Pagar(comando.FinanceiroId, _relogio.Agora());
        await _unidade.SalvarAsync(cancelamento);
        var nomes = await _categorias.NomesAsync(cancelamento);
        return DespesaMapeamento.ParaItem(despesa, nomes);
    }
}
