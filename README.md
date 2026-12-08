# Controle de despesas

Sistema interno de despesas e reembolsos em **.NET 10**. Um colaborador lança o gasto, anexa o comprovante e envia. O gestor aprova ou recusa. O financeiro marca como pago e vê o total por categoria.

A base já roda. O que falta para treinar entrevista está em [docs/trilha](docs/trilha/README.md).

## Stack e o que as vagas pedem

| O que a vaga pede | Onde está aqui |
| --- | --- |
| .NET, C#, ASP.NET Core | API e Blazor em `net10.0` |
| SQL Server | `docker-compose.yml` e a migration `Inicial` |
| EF Core | escrita, consulta das listas e Identity |
| Dapper | relatório por categoria |
| Clean Architecture, CQRS, SOLID | Domain, Application (MediatR), Infrastructure, Api |
| JWT | `POST /api/auth/entrar` |
| xUnit e Moq | `tests/` |
| Docker e GitHub Actions | `Dockerfile`, `docker-compose.yml`, `.github/workflows/ci.yml` |
| RabbitMQ | fila `despesas.enviadas` ao enviar a despesa |
| Blazor | cliente em C#. Angular e React dominam o volume de vagas; esta API é o contrato que esses frontends consumiriam |

Redis, consumer da fila, FluentValidation e OAuth2/OpenID Connect ficam na trilha. MongoDB não entra: despesa, status e pagamento pedem transação relacional.

O MediatR está na 12.5.0, ainda com licença Apache-2.0. A partir da 13 a licença passou a ser comercial.

## Subir no dia a dia

É preciso o [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) e o Docker Desktop.

```powershell
docker compose up sqlserver rabbitmq -d
dotnet run --project src/ControleDespesas.Api --launch-profile http
dotnet run --project src/ControleDespesas.Web --launch-profile http
```

- API e Swagger: http://localhost:5080/swagger
- Tela: http://localhost:5136
- Fila: http://localhost:15672 (guest / guest)

`docker compose up --build` também sobe a API. A tela continua no `dotnet run` do projeto Web.

Senhas abaixo são de laboratório, gravadas de propósito para o seed local. Não use estes valores fora da sua máquina.

| Papel | E-mail | Senha |
| --- | --- | --- |
| Colaborador | colaborador@empresa.local | Senha@123 |
| Gestor | gestor@empresa.local | Senha@123 |
| Financeiro | financeiro@empresa.local | Senha@123 |

O SQL Server local aceita o usuário `sa` com a senha `Despesas@Dev2026`.

## Testes

```powershell
dotnet test
```

O teste de API troca o SQL Server por SQLite para rodar sem Docker. O uso real continua no SQL Server.

## Mapa da solution

Veja [docs/arquitetura.md](docs/arquitetura.md).
