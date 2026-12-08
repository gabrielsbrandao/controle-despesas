using ControleDespesas.Application.Excecoes;
using ControleDespesas.Domain;
using Microsoft.AspNetCore.Diagnostics;

namespace ControleDespesas.Api.Erros;

public sealed class TratamentoDeErros : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext http,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, titulo) = exception switch
        {
            RegraDespesaException => (StatusCodes.Status400BadRequest, "Regra de despesa"),
            NaoEncontradoException => (StatusCodes.Status404NotFound, "Não encontrado"),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno")
        };

        var ambiente = http.RequestServices.GetRequiredService<IHostEnvironment>();
        var detalhe = status == StatusCodes.Status500InternalServerError && ambiente.IsProduction()
            ? "Falha ao processar o pedido."
            : exception.Message;

        http.Response.StatusCode = status;
        await http.Response.WriteAsJsonAsync(new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = detalhe
        }, cancellationToken);
        return true;
    }
}
