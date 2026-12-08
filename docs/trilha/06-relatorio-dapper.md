# 6. Relatório paginado com Dapper

## Conceito

Lista grande não volta inteira. Página, tamanho e total são o contrato. Dapper cabe aqui porque é leitura agregada, sem o agregado `Despesa`.

## Onde olhar

- `src/ControleDespesas.Infrastructure/Persistencia/RelatorioDapper.cs`
- `RelatorioPorCategoriaHandler`
- `Financeiro.razor` — onde o total do mês aparece

## Tarefa

Crie `GET /api/relatorios/por-colaborador?inicio&fim&pagina&tamanho`. A SQL agrupa valor aprovado e pago por colaborador, com `OFFSET/FETCH` no SQL Server. Devolva os itens e o total de linhas. Na tela do financeiro, mostre a página e os botões anterior/próxima.

O teste de API usa SQLite, e `OFFSET/FETCH` é sintaxe do SQL Server. Deixe este relatório coberto por um teste do handler com Moq em `IRelatorioDespesas`, e documente no README que a SQL roda no SQL Server.

## Critério de pronto

Tamanho de página acima de 50 volta 400. Página sem dados volta lista vazia e total zero, não 404.

## Na entrevista

“EF Core para o que muda estado. Dapper para o relatório, com a paginação no banco, não na memória.”
