# 5. Teste da recusa com Moq

## Conceito

O teste do handler não sobe banco nem fila. Moq substitui as portas. O teste de domínio já garante a regra; este garante a orquestração.

## Onde olhar

- `tests/ControleDespesas.Application.Tests/EnviarDespesaHandlerTestes.cs` — o modelo a copiar
- `RecusarDespesaHandler` em `Comandos.cs`

## Tarefa

Escreva dois testes para `RecusarDespesaHandler`.

- Com motivo, grava e o status fica `Recusada`.
- Com motivo em branco, lança `RegraDespesaException` e `IUnidadeDeTrabalho.SalvarAsync` não é chamado.

## Critério de pronto

`dotnet test` mostra os dois casos. Nenhum dos dois abre conexão com SQL Server.

## Na entrevista

“Teste de unidade do handler usa Moq nas interfaces. Teste de integração sobe o host. Eu não uso um no lugar do outro.”
