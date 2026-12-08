using ControleDespesas.Application.Despesas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ControleDespesas.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/categorias")]
public sealed class CategoriasController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriasController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public Task<IReadOnlyList<CategoriaItem>> Listar(CancellationToken cancelamento) =>
        _mediator.Send(new ListarCategoriasConsulta(), cancelamento);
}
