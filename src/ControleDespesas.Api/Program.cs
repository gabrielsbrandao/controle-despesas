using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using ControleDespesas.Api.Autenticacao;
using ControleDespesas.Api.Erros;
using ControleDespesas.Application;
using ControleDespesas.Infrastructure;
using ControleDespesas.Infrastructure.Inicializacao;
using ControleDespesas.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAplicacao();
builder.Services.AddInfraestrutura(builder.Configuration);
builder.Services.AddSingleton<TokenJwt>();
builder.Services.AddExceptionHandler<TratamentoDeErros>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers()
    .AddJsonOptions(opcoes => opcoes.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("sqlserver");

var chaveJwt = builder.Configuration["Jwt:Chave"];
if (string.IsNullOrWhiteSpace(chaveJwt))
    throw new InvalidOperationException("Defina Jwt:Chave.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Emissor"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveJwt)),
            ValidateLifetime = true,
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization(opcoes =>
{
    opcoes.AddPolicy("Gestor", politica => politica.RequireRole("Gestor"));
    opcoes.AddPolicy("Financeiro", politica => politica.RequireRole("Financeiro"));
});

var origem = builder.Configuration["Cors:Origem"] ?? "http://localhost:5136";
builder.Services.AddCors(opcoes =>
    opcoes.AddPolicy("web", politica => politica.WithOrigins(origem).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

await BancoPreparado.AplicarAsync(
    app.Services,
    app.Environment.IsEnvironment("Testing"),
    app.Lifetime.ApplicationStopping);

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("web");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();

public partial class Program;
