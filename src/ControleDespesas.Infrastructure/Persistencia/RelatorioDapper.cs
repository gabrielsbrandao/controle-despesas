using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Application.Despesas;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ControleDespesas.Infrastructure.Persistencia;

public sealed class RelatorioDapper : IRelatorioDespesas
{
    private readonly string _conexao;

    public RelatorioDapper(string conexao) => _conexao = conexao;

    public async Task<IReadOnlyList<TotalCategoria>> SomarPorCategoriaAsync(
        DateOnly inicio,
        DateOnly fim,
        CancellationToken cancelamento)
    {
        const string sql = """
            SELECT c.Nome AS Categoria, SUM(d.Valor) AS Total
            FROM Despesas d
            INNER JOIN Categorias c ON c.Id = d.CategoriaId
            WHERE d.Status IN (@aprovada, @paga)
              AND d.DataCompetencia >= @inicio
              AND d.DataCompetencia <= @fim
            GROUP BY c.Nome
            ORDER BY c.Nome
            """;

        await using var conexao = new SqlConnection(_conexao);
        var linhas = await conexao.QueryAsync<TotalCategoria>(
            new CommandDefinition(
                sql,
                new
                {
                    aprovada = nameof(Domain.StatusDespesa.Aprovada),
                    paga = nameof(Domain.StatusDespesa.Paga),
                    inicio = inicio.ToDateTime(TimeOnly.MinValue),
                    fim = fim.ToDateTime(TimeOnly.MinValue)
                },
                cancellationToken: cancelamento));
        return linhas.ToList();
    }
}
