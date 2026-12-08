using ControleDespesas.Domain;

namespace ControleDespesas.Application.Despesas;

public sealed record CategoriaItem(Guid Id, string Nome);

public sealed record DespesaItem(
    Guid Id,
    Guid ColaboradorId,
    Guid CategoriaId,
    string Categoria,
    string Descricao,
    decimal Valor,
    DateOnly DataCompetencia,
    StatusDespesa Status,
    string? MotivoRecusa,
    int Comprovantes);

public sealed record TotalCategoria(string Categoria, decimal Total);

public sealed record ArquivoBaixado(Stream Conteudo, string NomeArquivo, string TipoConteudo);

public static class DespesaMapeamento
{
    public static DespesaItem ParaItem(Despesa despesa, IReadOnlyDictionary<Guid, string> nomes) =>
        new(
            despesa.Id,
            despesa.ColaboradorId,
            despesa.CategoriaId,
            nomes.GetValueOrDefault(despesa.CategoriaId, ""),
            despesa.Descricao,
            despesa.Valor,
            despesa.DataCompetencia,
            despesa.Status,
            despesa.MotivoRecusa,
            despesa.Comprovantes.Count);
}
