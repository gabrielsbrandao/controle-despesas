using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ControleDespesas.Web.Autenticacao;

namespace ControleDespesas.Web.Servicos;

public sealed class DespesasCliente
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;

    public DespesasCliente(HttpClient http) => _http = http;

    public async Task<SessaoGuardada> EntrarAsync(string email, string senha, CancellationToken cancelamento = default)
    {
        var resposta = await _http.PostAsJsonAsync("api/auth/entrar", new { email, senha }, Json, cancelamento);
        await GarantirAsync(resposta);
        return (await resposta.Content.ReadFromJsonAsync<SessaoGuardada>(Json, cancelamento))!;
    }

    public async Task<IReadOnlyList<CategoriaRemota>> CategoriasAsync(CancellationToken cancelamento = default)
    {
        var resposta = await _http.GetAsync("api/categorias", cancelamento);
        await GarantirAsync(resposta);
        return (await resposta.Content.ReadFromJsonAsync<List<CategoriaRemota>>(Json, cancelamento))!;
    }

    public async Task<IReadOnlyList<DespesaRemota>> MinhasAsync(CancellationToken cancelamento = default) =>
        await LerListaAsync("api/despesas/minhas", cancelamento);

    public async Task<IReadOnlyList<DespesaRemota>> AprovacaoAsync(CancellationToken cancelamento = default) =>
        await LerListaAsync("api/despesas/aprovacao", cancelamento);

    public async Task<IReadOnlyList<DespesaRemota>> PagamentoAsync(CancellationToken cancelamento = default) =>
        await LerListaAsync("api/despesas/pagamento", cancelamento);

    public async Task<DespesaRemota> CriarAsync(CriarDespesaPedido pedido, CancellationToken cancelamento = default)
    {
        var resposta = await _http.PostAsJsonAsync("api/despesas", pedido, Json, cancelamento);
        await GarantirAsync(resposta);
        return (await resposta.Content.ReadFromJsonAsync<DespesaRemota>(Json, cancelamento))!;
    }

    public async Task AnexarAsync(Guid despesaId, string nome, string tipo, Stream conteudo, CancellationToken cancelamento = default)
    {
        using var formulario = new MultipartFormDataContent();
        var arquivo = new StreamContent(conteudo);
        arquivo.Headers.ContentType = new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(tipo) ? "application/octet-stream" : tipo);
        formulario.Add(arquivo, "arquivo", nome);
        var resposta = await _http.PostAsync($"api/despesas/{despesaId}/comprovante", formulario, cancelamento);
        await GarantirAsync(resposta);
    }

    public Task EnviarAsync(Guid despesaId, CancellationToken cancelamento = default) =>
        PostSemCorpoAsync($"api/despesas/{despesaId}/enviar", cancelamento);

    public Task AprovarAsync(Guid despesaId, CancellationToken cancelamento = default) =>
        PostSemCorpoAsync($"api/despesas/{despesaId}/aprovar", cancelamento);

    public async Task RecusarAsync(Guid despesaId, string motivo, CancellationToken cancelamento = default)
    {
        var resposta = await _http.PostAsJsonAsync($"api/despesas/{despesaId}/recusar", new { motivo }, Json, cancelamento);
        await GarantirAsync(resposta);
    }

    public Task PagarAsync(Guid despesaId, CancellationToken cancelamento = default) =>
        PostSemCorpoAsync($"api/despesas/{despesaId}/pagar", cancelamento);

    public async Task<IReadOnlyList<TotalRemoto>> TotaisAsync(DateOnly inicio, DateOnly fim, CancellationToken cancelamento = default)
    {
        var resposta = await _http.GetAsync($"api/relatorios/por-categoria?inicio={inicio:yyyy-MM-dd}&fim={fim:yyyy-MM-dd}", cancelamento);
        await GarantirAsync(resposta);
        return (await resposta.Content.ReadFromJsonAsync<List<TotalRemoto>>(Json, cancelamento))!;
    }

    private async Task<IReadOnlyList<DespesaRemota>> LerListaAsync(string rota, CancellationToken cancelamento)
    {
        var resposta = await _http.GetAsync(rota, cancelamento);
        await GarantirAsync(resposta);
        return (await resposta.Content.ReadFromJsonAsync<List<DespesaRemota>>(Json, cancelamento))!;
    }

    private async Task PostSemCorpoAsync(string rota, CancellationToken cancelamento)
    {
        var resposta = await _http.PostAsync(rota, content: null, cancelamento);
        await GarantirAsync(resposta);
    }

    private static async Task GarantirAsync(HttpResponseMessage resposta)
    {
        if (resposta.IsSuccessStatusCode)
            return;

        var detalhe = await resposta.Content.ReadAsStringAsync();
        try
        {
            using var documento = JsonDocument.Parse(detalhe);
            if (documento.RootElement.TryGetProperty("detail", out var detail))
                detalhe = detail.GetString() ?? detalhe;
        }
        catch (JsonException)
        {
            detalhe = resposta.ReasonPhrase ?? "A API recusou o pedido.";
        }

        throw new ApiException(string.IsNullOrWhiteSpace(detalhe) ? "A API recusou o pedido." : detalhe);
    }
}
