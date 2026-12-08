using ControleDespesas.Application.Despesas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ControleDespesas.Api.Controllers;

[ApiController]
[Authorize(Policy = "Financeiro")]
[Route("api/relatorios")]
public sealed class RelatoriosController : ControllerBase
{
    private readonly IMediator _mediator;

    public RelatoriosController(IMediator mediator) => _mediator = mediator;

    [HttpGet("por-categoria")]
    public Task<IReadOnlyList<TotalCategoria>> PorCategoria(
        [FromQuery] DateOnly inicio,
        [FromQuery] DateOnly fim,
        CancellationToken cancelamento) =>
        _mediator.Send(new RelatorioPorCategoriaConsulta(inicio, fim), cancelamento);
}
