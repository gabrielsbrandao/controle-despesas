# 10. Outbox

## Conceito

Hoje o handler grava a despesa e depois publica. Se o Rabbit cair no meio, o status fica `Enviada` e a mensagem some. Outbox grava o evento na mesma transação da despesa. Outro processo publica depois.

## Onde olhar

- `EnviarDespesaHandler` — `SalvarAsync` e em seguida `PublicarAsync`
- `PublicadorRabbitMq` — o `catch` que só escreve warning
- `AppDbContext` — a transação do EF

## Tarefa

Crie a tabela `CaixaDeSaida` com id, tipo, payload e `PublicadoEm`. No envio, inclua a linha na mesma `SaveChanges` da despesa. Um `BackgroundService` lê o que ainda não foi publicado, manda para a fila e marca `PublicadoEm`. Tire a publicação direta do handler.

## Critério de pronto

Com o Rabbit parado, enviar a despesa grava a linha na caixa. Ao subir o Rabbit, o worker publica e preenche `PublicadoEm`. Não fica mensagem duplicada se o worker rodar de novo.

## Na entrevista

“Os dois efeitos, banco e fila, não commitam juntos. A caixa de saída é a ponte: o evento nasce na mesma transação do estado.”
