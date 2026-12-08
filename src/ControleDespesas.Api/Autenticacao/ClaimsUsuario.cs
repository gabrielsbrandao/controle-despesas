using System.Security.Claims;

namespace ControleDespesas.Api.Autenticacao;

public static class ClaimsUsuario
{
    public static Guid Id(this ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException();
        return Guid.Parse(valor);
    }

    public static bool VeTodas(this ClaimsPrincipal usuario) =>
        usuario.IsInRole("Gestor") || usuario.IsInRole("Financeiro");
}
