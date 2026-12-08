using Microsoft.AspNetCore.Identity;

namespace ControleDespesas.Infrastructure.Identidade;

public sealed class Usuario : IdentityUser<Guid>
{
    public string Nome { get; set; } = "";
}
