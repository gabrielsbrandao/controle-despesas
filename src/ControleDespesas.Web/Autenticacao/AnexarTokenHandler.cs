using System.Net.Http.Headers;

namespace ControleDespesas.Web.Autenticacao;

public sealed class AnexarTokenHandler : DelegatingHandler
{
    private readonly SessaoAtual _sessao;

    public AnexarTokenHandler(SessaoAtual sessao) => _sessao = sessao;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(_sessao.Token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sessao.Token);

        return base.SendAsync(request, cancellationToken);
    }
}
