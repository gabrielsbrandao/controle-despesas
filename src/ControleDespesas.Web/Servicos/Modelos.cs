namespace ControleDespesas.Web.Servicos;

public sealed record CategoriaRemota(Guid Id, string Nome);

public sealed record DespesaRemota(
    Guid Id,
    Guid ColaboradorId,
    Guid CategoriaId,
    string Categoria,
    string Descricao,
    decimal Valor,
    DateOnly DataCompetencia,
    string Status,
    string? MotivoRecusa,
    int Comprovantes);

public sealed record TotalRemoto(string Categoria, decimal Total);

public sealed record CriarDespesaPedido(Guid CategoriaId, string Descricao, decimal Valor, DateOnly DataCompetencia);

public sealed class ApiException : Exception
{
    public ApiException(string mensagem) : base(mensagem)
    {
    }
}
