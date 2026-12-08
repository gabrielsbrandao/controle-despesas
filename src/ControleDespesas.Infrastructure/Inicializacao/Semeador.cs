using ControleDespesas.Domain;
using ControleDespesas.Infrastructure.Identidade;
using ControleDespesas.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ControleDespesas.Infrastructure.Inicializacao;

public static class DadosLaboratorio
{
    public const string Senha = "Senha@123";

    public static readonly Guid Alimentacao = Guid.Parse("4f6d1a2e-1c4b-4a6e-9d2a-6b8e0c1f1001");
    public static readonly Guid Transporte = Guid.Parse("4f6d1a2e-1c4b-4a6e-9d2a-6b8e0c1f1002");
    public static readonly Guid Hospedagem = Guid.Parse("4f6d1a2e-1c4b-4a6e-9d2a-6b8e0c1f1003");
    public static readonly Guid Material = Guid.Parse("4f6d1a2e-1c4b-4a6e-9d2a-6b8e0c1f1004");
}

public static class BancoPreparado
{
    public static async Task AplicarAsync(IServiceProvider servicos, bool testes, CancellationToken cancelamento)
    {
        await using var escopo = servicos.CreateAsyncScope();
        var logger = escopo.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Banco");
        var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();

        for (var tentativa = 1; tentativa <= 15; tentativa++)
        {
            try
            {
                if (testes)
                    await contexto.Database.EnsureCreatedAsync(cancelamento);
                else
                    await contexto.Database.MigrateAsync(cancelamento);

                await Semeador.GarantirAsync(escopo.ServiceProvider, cancelamento);
                return;
            }
            catch (Exception ex) when (tentativa < 15 && !testes)
            {
                logger.LogWarning(ex, "Banco ainda não aceitou a conexão. Tentativa {Tentativa}.", tentativa);
                await Task.Delay(TimeSpan.FromSeconds(2), cancelamento);
            }
        }
    }
}

public static class Semeador
{
    public static async Task GarantirAsync(IServiceProvider servicos, CancellationToken cancelamento)
    {
        var contexto = servicos.GetRequiredService<AppDbContext>();
        var papeis = servicos.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var usuarios = servicos.GetRequiredService<UserManager<Usuario>>();

        foreach (var papel in new[] { "Colaborador", "Gestor", "Financeiro" })
        {
            if (!await papeis.RoleExistsAsync(papel))
            {
                var criado = await papeis.CreateAsync(new IdentityRole<Guid>(papel) { Id = Guid.NewGuid() });
                if (!criado.Succeeded)
                    throw new InvalidOperationException(criado.Errors.First().Description);
            }
        }

        await GarantirUsuarioAsync(usuarios, "Ana Lima", "colaborador@empresa.local", "Colaborador");
        await GarantirUsuarioAsync(usuarios, "Bruno Costa", "gestor@empresa.local", "Gestor");
        await GarantirUsuarioAsync(usuarios, "Carla Nunes", "financeiro@empresa.local", "Financeiro");

        if (!await contexto.Categorias.AnyAsync(cancelamento))
        {
            contexto.Categorias.AddRange(
                new Categoria(DadosLaboratorio.Alimentacao, "Alimentação"),
                new Categoria(DadosLaboratorio.Transporte, "Transporte"),
                new Categoria(DadosLaboratorio.Hospedagem, "Hospedagem"),
                new Categoria(DadosLaboratorio.Material, "Material"));
            await contexto.SaveChangesAsync(cancelamento);
        }
    }

    private static async Task GarantirUsuarioAsync(UserManager<Usuario> usuarios, string nome, string email, string papel)
    {
        var existente = await usuarios.FindByEmailAsync(email);
        if (existente is not null)
            return;

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = nome,
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };
        var criado = await usuarios.CreateAsync(usuario, DadosLaboratorio.Senha);
        if (!criado.Succeeded)
            throw new InvalidOperationException(criado.Errors.First().Description);

        var papelCriado = await usuarios.AddToRoleAsync(usuario, papel);
        if (!papelCriado.Succeeded)
            throw new InvalidOperationException(papelCriado.Errors.First().Description);
    }
}
