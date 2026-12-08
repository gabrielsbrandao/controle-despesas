using ControleDespesas.Api.Autenticacao;
using ControleDespesas.Infrastructure.Identidade;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ControleDespesas.Api.Controllers;

public sealed record EntrarRequest(string Email, string Senha);
public sealed record SessaoResponse(string Token, string Nome, IList<string> Papeis);

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<Usuario> _usuarios;
    private readonly SignInManager<Usuario> _acesso;
    private readonly TokenJwt _token;

    public AuthController(UserManager<Usuario> usuarios, SignInManager<Usuario> acesso, TokenJwt token)
    {
        _usuarios = usuarios;
        _acesso = acesso;
        _token = token;
    }

    [AllowAnonymous]
    [HttpPost("entrar")]
    public async Task<ActionResult<SessaoResponse>> Entrar(EntrarRequest pedido)
    {
        var usuario = await _usuarios.FindByEmailAsync(pedido.Email);
        if (usuario is null)
            return Unauthorized();

        var senha = await _acesso.CheckPasswordSignInAsync(usuario, pedido.Senha, lockoutOnFailure: false);
        if (!senha.Succeeded)
            return Unauthorized();

        var papeis = await _usuarios.GetRolesAsync(usuario);
        return new SessaoResponse(_token.Emitir(usuario, papeis), usuario.Nome, papeis);
    }
}
