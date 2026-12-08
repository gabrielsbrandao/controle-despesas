# 9. Health checks

## Conceito

`/health` diz se o processo aceita trabalho. SQL Server fora e RabbitMQ fora são falhas diferentes: um impede gravar, o outro impede avisar.

## Onde olhar

- `src/ControleDespesas.Api/Program.cs` — já existe `AddDbContextCheck` em `/health`
- `docker-compose.yml`

## Tarefa

Separe `/health/live` (o processo subiu) de `/health/ready` (SQL Server e RabbitMQ respondem). Use os pacotes de health check compatíveis com `net10.0`. No compose, a API só fica saudável quando os dois checks passam.

## Critério de pronto

Com o compose no ar, `/health/ready` responde 200. Com o Rabbit parado, responde 503 e o corpo cita o check do Rabbit, sem derrubar o check do SQL.

## Na entrevista

“Live é processo vivo. Ready é dependência pronta. Kubernetes e o App Service usam os dois para coisas diferentes.”
