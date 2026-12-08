using ControleDespesas.Api.Autenticacao;
using ControleDespesas.Application.Despesas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ControleDespesas.Api.Controllers;

public sealed record CriarDespesaRequest(Guid CategoriaId, string Descricao, decimal Valor, DateOnly DataCompetencia);
public sealed record RecusarRequest(string Motivo);

[ApiController]
[Authorize]
[Route("api/despesas")]
public sealed class DespesasController : ControllerBase
{
    private readonly IMediator _mediator;

    public DespesasController(IMediator mediator) => _mediator = mediator;

    [HttpGet("minhas")]
    public Task<IReadOnlyList<DespesaItem>> Minhas(CancellationToken cancelamento) =>
        _mediator.Send(new ListarMinhasDespesasConsulta(User.Id()), cancelamento);

    [HttpGet("{id:guid}")]
    public Task<DespesaItem> Obter(Guid id, CancellationToken cancelamento) =>
        _mediator.Send(new ObterDespesaConsulta(id, User.Id(), User.VeTodas()), cancelamento);

    [HttpPost]
    public Task<DespesaItem> Criar(CriarDespesaRequest pedido, CancellationToken cancelamento) =>
        _mediator.Send(
            new CriarDespesaCommand(User.Id(), pedido.CategoriaId, pedido.Descricao, pedido.Valor, pedido.DataCompetencia),
            cancelamento);

    [HttpPost("{id:guid}/comprovante")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> Anexar(Guid id, IFormFile arquivo, CancellationToken cancelamento)
    {
        if (arquivo is null || arquivo.Length == 0)
            return BadRequest(new ProblemDetails { Title = "Regra de despesa", Detail = "Envie um comprovante." });

        await using var conteudo = arquivo.OpenReadStream();
        await _mediator.Send(
            new AnexarComprovanteCommand(id, User.Id(), arquivo.FileName, arquivo.ContentType, conteudo),
            cancelamento);
        return NoContent();
    }

    [HttpGet("{id:guid}/comprovantes/{comprovanteId:guid}")]
    public async Task<IActionResult> Baixar(Guid id, Guid comprovanteId, CancellationToken cancelamento)
    {
        var arquivo = await _mediator.Send(
            new BaixarComprovanteConsulta(id, comprovanteId, User.Id(), User.VeTodas()),
            cancelamento);
        return File(arquivo.Conteudo, arquivo.TipoConteudo, arquivo.NomeArquivo);
    }

    [HttpPost("{id:guid}/enviar")]
    public Task<DespesaItem> Enviar(Guid id, CancellationToken cancelamento) =>
        _mediator.Send(new EnviarDespesaCommand(id, User.Id()), cancelamento);

    [Authorize(Policy = "Gestor")]
    [HttpGet("aprovacao")]
    public Task<IReadOnlyList<DespesaItem>> Aprovacao(CancellationToken cancelamento) =>
        _mediator.Send(new ListarPorStatusConsulta(Domain.StatusDespesa.Enviada), cancelamento);

    [Authorize(Policy = "Gestor")]
    [HttpPost("{id:guid}/aprovar")]
    public Task<DespesaItem> Aprovar(Guid id, CancellationToken cancelamento) =>
        _mediator.Send(new AprovarDespesaCommand(id, User.Id()), cancelamento);

    [Authorize(Policy = "Gestor")]
    [HttpPost("{id:guid}/recusar")]
    public Task<DespesaItem> Recusar(Guid id, RecusarRequest pedido, CancellationToken cancelamento) =>
        _mediator.Send(new RecusarDespesaCommand(id, User.Id(), pedido.Motivo), cancelamento);

    [Authorize(Policy = "Financeiro")]
    [HttpGet("pagamento")]
    public Task<IReadOnlyList<DespesaItem>> Pagamento(CancellationToken cancelamento) =>
        _mediator.Send(new ListarPorStatusConsulta(Domain.StatusDespesa.Aprovada), cancelamento);

    [Authorize(Policy = "Financeiro")]
    [HttpPost("{id:guid}/pagar")]
    public Task<DespesaItem> Pagar(Guid id, CancellationToken cancelamento) =>
        _mediator.Send(new PagarDespesaCommand(id, User.Id()), cancelamento);
}
