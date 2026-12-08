using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace ControleDespesas.Web.Autenticacao;

public sealed class ProvedorAutenticacao : AuthenticationStateProvider
{
    private readonly ProtectedSessionStorage _armazenamento;
    private readonly SessaoAtual _sessao;
    private ClaimsPrincipal _atual = new(new ClaimsIdentity());

    public ProvedorAutenticacao(ProtectedSessionStorage armazenamento, SessaoAtual sessao)
    {
        _armazenamento = armazenamento;
        _sessao = sessao;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(_atual));

    public async Task RestaurarAsync()
    {
        try
        {
            var guardada = await _armazenamento.GetAsync<SessaoGuardada>("sessao");
            if (guardada.Success && guardada.Value is not null)
                Aplicar(guardada.Value);
            else
                Limpar();
        }
        catch (InvalidOperationException)
        {
            Limpar();
        }

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task EntrarAsync(SessaoGuardada sessao)
    {
        await _armazenamento.SetAsync("sessao", sessao);
        Aplicar(sessao);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task SairAsync()
    {
        await _armazenamento.DeleteAsync("sessao");
        Limpar();
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    private void Aplicar(SessaoGuardada sessao)
    {
        _sessao.Token = sessao.Token;
        var claims = new List<Claim> { new(ClaimTypes.Name, sessao.Nome) };
        claims.AddRange(sessao.Papeis.Select(papel => new Claim(ClaimTypes.Role, papel)));
        _atual = new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType: "jwt"));
    }

    private void Limpar()
    {
        _sessao.Token = null;
        _atual = new ClaimsPrincipal(new ClaimsIdentity());
    }
}
