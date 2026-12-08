using System.Globalization;
using ControleDespesas.Web.Autenticacao;
using ControleDespesas.Web.Components;
using ControleDespesas.Web.Servicos;
using Microsoft.AspNetCore.Components.Authorization;

var cultura = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

var builder = WebApplication.CreateBuilder(args);
var api = builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5080";

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();
builder.Services.AddScoped<SessaoAtual>();
builder.Services.AddScoped<ProvedorAutenticacao>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<ProvedorAutenticacao>());
builder.Services.AddTransient<AnexarTokenHandler>();
builder.Services.AddHttpClient<DespesasCliente>(cliente => cliente.BaseAddress = new Uri(api))
    .AddHttpMessageHandler<AnexarTokenHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
