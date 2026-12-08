# 1. Centro de custo

## Conceito

Um campo novo atravessa todas as camadas: regra no agregado, coluna no SQL Server, command, API e tela. É o caminho que você vai repetir em qualquer vaga.

## Onde olhar

- `src/ControleDespesas.Domain/Despesa.cs` — o agregado só muda por método
- `src/ControleDespesas.Infrastructure/Persistencia/Mapeamentos.cs` — configuração do EF
- `src/ControleDespesas.Infrastructure/Persistencia/Migrations` — a migration `Inicial`
- `src/ControleDespesas.Web/Components/Pages/NovaDespesa.razor`

## Tarefa

Inclua `CentroDeCusto` na despesa. Texto obrigatório, no máximo 40 caracteres, sem espaço nas pontas. Gere uma migration nova com `dotnet ef migrations add CentroDeCusto`. Mostre o valor na lista e peça o campo na tela de nova despesa.

## Critério de pronto

`dotnet test` continua verde. `dotnet ef database update` cria a coluna. Uma despesa sem centro de custo não é criada, e a mensagem volta como ProblemDetails.

## Na entrevista

“A regra mora no domínio. O EF só persiste. A migration é o contrato com o SQL Server: eu não altero tabela na mão.”
