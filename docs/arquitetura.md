# Arquitetura

Quatro projetos de produção e um cliente. A regra de negócio não conhece EF, HTTP nem fila.

```mermaid
flowchart LR
  Web[Blazor] -->|JWT| Api[ASP.NET Core]
  Api --> App[Application e MediatR]
  App --> Dom[Domain]
  App --> Infra[Infrastructure]
  Infra --> Sql[(SQL Server)]
  Infra --> Disco[Comprovantes]
  Infra --> Fila[RabbitMQ]
```

## Projetos

- `ControleDespesas.Domain` — `Despesa`, `Comprovante`, `Categoria` e o enum de status. O agregado decide o que pode mudar.
- `ControleDespesas.Application` — commands e queries com MediatR. Interfaces de repositório, arquivo, relatório e fila.
- `ControleDespesas.Infrastructure` — EF Core no SQL Server, Dapper no relatório, Identity, disco e RabbitMQ.
- `ControleDespesas.Api` — controllers, JWT, policies, ProblemDetails, Swagger e `/health`.
- `ControleDespesas.Web` — Blazor Interactive Server. Fala com a API por HTTP e não referencia as outras camadas.

## Status

`Rascunho` → `Enviada` → `Aprovada` → `Paga`. De `Enviada` também dá para ir a `Recusada`.

Regras que já estão no agregado:

- valor maior que zero e data que não seja futura
- envio exige comprovante
- ninguém aprova ou recusa a própria despesa
- pagar só o que foi aprovado

## Escrita e leitura

Commands passam pelo repositório EF e gravam o agregado inteiro. Listas usam uma consulta EF sem rastrear entidade. O total por categoria usa Dapper, porque é agregação e não precisa do objeto de domínio.

## O que ainda é simples de propósito

Publicar na fila acontece depois do `SaveChanges`. Se o RabbitMQ estiver fora, a despesa fica enviada e o evento pode se perder. A atividade de outbox trata isso.

O login emite um JWT próprio. Não é OAuth2 nem OpenID Connect. A trilha explica a diferença e o que mudaria com Keycloak.
