using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ControleDespesas.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace ControleDespesas.Api.Tests;

public class FluxoEnviarDespesaTestes : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _cliente;

    public FluxoEnviarDespesaTestes(ApiFactory fabrica) => _cliente = fabrica.CreateClient();

    [Fact]
    public async Task Colaborador_cria_anexa_e_envia()
    {
        var sessao = await EntrarAsync();
        _cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sessao.Token);

        var categorias = await _cliente.GetFromJsonAsync<List<CategoriaResposta>>("api/categorias", Json);
        Assert.NotNull(categorias);
        Assert.NotEmpty(categorias);

        var criada = await _cliente.PostAsJsonAsync("api/despesas", new
        {
            categoriaId = categorias[0].Id,
            descricao = "Táxi até o cliente",
            valor = 42.5m,
            dataCompetencia = "2026-12-01"
        }, Json);
        Assert.True(criada.IsSuccessStatusCode, await criada.Content.ReadAsStringAsync());
        var despesa = (await criada.Content.ReadFromJsonAsync<DespesaResposta>(Json))!;

        using var formulario = new MultipartFormDataContent();
        var arquivo = new ByteArrayContent(Encoding.UTF8.GetBytes("%PDF-1.4"));
        arquivo.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        formulario.Add(arquivo, "arquivo", "nota.pdf");
        var anexo = await _cliente.PostAsync($"api/despesas/{despesa.Id}/comprovante", formulario);
        Assert.True(anexo.IsSuccessStatusCode, await anexo.Content.ReadAsStringAsync());

        var enviada = await _cliente.PostAsync($"api/despesas/{despesa.Id}/enviar", content: null);
        Assert.True(enviada.IsSuccessStatusCode, await enviada.Content.ReadAsStringAsync());
        var corpo = (await enviada.Content.ReadFromJsonAsync<DespesaResposta>(Json))!;

        Assert.Equal("Enviada", corpo.Status);
    }

    private async Task<SessaoResposta> EntrarAsync()
    {
        var resposta = await _cliente.PostAsJsonAsync("api/auth/entrar", new
        {
            email = "colaborador@empresa.local",
            senha = "Senha@123"
        }, Json);
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<SessaoResposta>(Json))!;
    }

    private sealed record SessaoResposta(string Token, string Nome, string[] Papeis);
    private sealed record CategoriaResposta(Guid Id, string Nome);
    private sealed record DespesaResposta(Guid Id, string Status);
}

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _banco = Path.Combine(Path.GetTempPath(), $"despesas-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            var remover = services.Where(d =>
                d.ServiceType == typeof(AppDbContext) ||
                d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                d.ServiceType == typeof(IDbContextOptionsConfiguration<AppDbContext>)).ToList();
            foreach (var descritor in remover)
                services.Remove(descritor);

            services.AddDbContext<AppDbContext>(opcoes => opcoes.UseSqlite($"Data Source={_banco}"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        try
        {
            if (File.Exists(_banco))
                File.Delete(_banco);
        }
        catch (IOException)
        {
        }
    }
}
