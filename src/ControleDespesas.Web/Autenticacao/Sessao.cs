namespace ControleDespesas.Web.Autenticacao;

public sealed record SessaoGuardada(string Token, string Nome, string[] Papeis);

public sealed class SessaoAtual
{
    public string? Token { get; set; }
}
