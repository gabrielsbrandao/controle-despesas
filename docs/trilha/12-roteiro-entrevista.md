# 12. Roteiro de entrevista

Use este texto como ensaio, apontando para o código. Não decore frase solta.

## O que o sistema faz

É o reembolso interno. Colaborador lança, anexa comprovante e envia. Gestor aprova ou recusa. Financeiro paga. Cada transição está em `Despesa`, não no controller.

## Por que essas camadas

Domain não referencia EF nem ASP.NET. Application descreve o caso de uso com MediatR. Infrastructure implementa SQL Server, arquivo e fila. Api é o adaptador HTTP. Dá para trocar o Blazor por Angular ou React sem mexer na regra: os dois falariam com a mesma API.

## EF Core e Dapper

EF acompanha o agregado na escrita e nas listas. Dapper faz o `GROUP BY` do relatório em `RelatorioDapper`. Os dois usam o mesmo SQL Server. Eu não misturo os dois na mesma operação.

## SQL Server

A migration `Inicial` cria o schema. O compose sobe o servidor. O teste de API usa SQLite só para não depender do Docker na suíte; o ambiente de uso é SQL Server.

## JWT, OAuth2 e OpenID Connect

O login atual confere a senha no Identity e assina um JWT. Isso serve para a API. OAuth2 é o protocolo de delegação. OpenID Connect é a identidade em cima dele. Numa empresa, o próximo passo é um provedor (Keycloak, Entra ID) emitindo o token, e esta API só validando. Eu não guardaria senha de colaborador para sempre neste banco.

## CQRS

Command muda estado: criar, enviar, aprovar, pagar. Query só lê: minhas despesas, fila, relatório. O handler de envio não devolve a lista da empresa inteira.

## Mensageria

Enviar a despesa publica `DespesaEnviada` na fila `despesas.enviadas`. Hoje, se o Rabbit falha, o warning fica no log e o evento pode se perder. A atividade de outbox é a correção que eu descreveria para uma vaga sênior.

## Testes

Domínio em xUnit, sem banco. Handler com Moq nas portas. Um fluxo HTTP com `WebApplicationFactory`. Eu digo o que cada um prova.

## Docker e CI

`docker compose up` sobe SQL Server, RabbitMQ e a API. O GitHub Actions roda `dotnet test` e o `docker build`. É o mínimo que uma vaga chama de DevOps neste projeto.

## O que eu ainda não fiz, e sei explicar

Redis, consumer, health de prontidão, outbox, time do gestor e um provedor OIDC. Estão na trilha. Em entrevista, eu descrevo o desenho e o que já existe para encaixar, em vez de dizer que está pronto.
