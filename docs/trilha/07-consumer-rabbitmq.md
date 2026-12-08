# 7. Consumer no RabbitMQ

## Conceito

Quem publica não deve processar. Um consumer lê a fila `despesas.enviadas` e faz um efeito colateral. Se falhar, a mensagem volta para a fila.

## Onde olhar

- `src/ControleDespesas.Infrastructure/Mensageria/Publicadores.cs`
- `EnviarDespesaHandler` — publica `DespesaEnviada` depois de gravar
- `docker-compose.yml` — o serviço `rabbitmq`

## Tarefa

Crie um `BackgroundService` que declara a mesma fila durável, consome com ack manual e grava um log com o id da despesa. Se o JSON for inválido, rejeite sem requeue. Suba o compose, envie uma despesa pela tela e veja a mensagem sair de `Ready` no painel http://localhost:15672.

## Critério de pronto

Com a API no ar e o Rabbit no compose, cada envio gera uma linha de log do consumer. Derrubar o consumer no meio do processamento devolve a mensagem à fila.

## Na entrevista

“O publicador avisa que a despesa foi enviada. O consumer reage. Os dois não compartilham tabela. Ack manual evita perder mensagem se o processo cair no meio.”
