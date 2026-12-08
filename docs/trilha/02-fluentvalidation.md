# 2. FluentValidation

## Conceito

Validar formato (tamanho, obrigatoriedade, faixa) antes do domínio evita poluir o agregado com checagem de formulário. A regra de negócio continua na `Despesa`.

## Onde olhar

- `src/ControleDespesas.Application/Despesas/Comandos.cs` — `CriarDespesaCommand`
- `src/ControleDespesas.Api/Erros/TratamentoDeErros.cs` — ProblemDetails
- `src/ControleDespesas.Api/Program.cs` — registro de serviços

## Tarefa

Adicione o pacote `FluentValidation.DependencyInjectionExtensions` no projeto Application, compatível com `net10.0`. Crie um validador para `CriarDespesaCommand`: descrição entre 3 e 400 caracteres, valor maior que zero e no máximo 50.000. Rode os validadores num pipeline do MediatR, antes do handler. Devolva 400 com os erros no ProblemDetails.

## Critério de pronto

Descrição vazia não chega em `Despesa.Criar`. O teste de domínio que já cobre valor zero continua passando. Um teste novo cobre o validador sem subir a API.

## Na entrevista

“FluentValidation olha o pedido. O agregado olha o invariante. Se os dois misturam, a regra fica presa no controller.”
