using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ControleDespesas.Infrastructure.Identidade;
using Microsoft.IdentityModel.Tokens;

namespace ControleDespesas.Api.Autenticacao;

public sealed class TokenJwt
{
    private readonly IConfiguration _configuracao;

    public TokenJwt(IConfiguration configuracao) => _configuracao = configuracao;

    public string Emitir(Usuario usuario, IEnumerable<string> papeis)
    {
        var chave = _configuracao["Jwt:Chave"]
            ?? throw new InvalidOperationException("Defina Jwt:Chave.");
        var credenciais = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave)),
            SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email ?? "")
        };
        claims.AddRange(papeis.Select(papel => new Claim(ClaimTypes.Role, papel)));

        var minutos = int.TryParse(_configuracao["Jwt:ExpiraMinutos"], out var valor) ? valor : 480;
        var token = new JwtSecurityToken(
            issuer: _configuracao["Jwt:Emissor"],
            audience: _configuracao["Jwt:Audiencia"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutos),
            signingCredentials: credenciais);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
