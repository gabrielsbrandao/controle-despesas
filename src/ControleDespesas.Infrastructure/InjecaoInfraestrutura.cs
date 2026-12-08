using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Infrastructure.Arquivos;
using ControleDespesas.Infrastructure.Identidade;
using ControleDespesas.Infrastructure.Mensageria;
using ControleDespesas.Infrastructure.Persistencia;
using ControleDespesas.Infrastructure.Tempo;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ControleDespesas.Infrastructure;

public static class InjecaoInfraestrutura
{
    public static IServiceCollection AddInfraestrutura(this IServiceCollection services, IConfiguration configuracao)
    {
        var conexao = configuracao.GetConnectionString("Padrao")
            ?? throw new InvalidOperationException("Defina ConnectionStrings:Padrao.");
        var pasta = configuracao["Arquivos:Pasta"] ?? "App_Data/comprovantes";

        services.AddDbContext<AppDbContext>(opcoes => opcoes.UseSqlServer(conexao));
        services.AddIdentityCore<Usuario>(opcoes =>
            {
                opcoes.Password.RequiredLength = 8;
                opcoes.Password.RequireDigit = true;
                opcoes.Password.RequireUppercase = true;
                opcoes.Password.RequireLowercase = true;
                opcoes.Password.RequireNonAlphanumeric = true;
                opcoes.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.AddScoped<IDespesaRepositorio, DespesaRepositorio>();
        services.AddScoped<IConsultaDespesas, ConsultaDespesas>();
        services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
        services.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();
        services.AddSingleton<IRelogio, RelogioSistema>();
        services.AddSingleton<IArquivoComprovante>(_ => new ArquivoComprovanteLocal(Path.GetFullPath(pasta)));
        services.AddScoped<IRelatorioDespesas>(_ => new RelatorioDapper(conexao));

        var rabbit = configuracao.GetSection("RabbitMQ").Get<RabbitOpcoes>() ?? new RabbitOpcoes();
        if (rabbit.Habilitado)
            services.AddSingleton<IPublicadorEventos>(sp => new PublicadorRabbitMq(rabbit, sp.GetRequiredService<ILogger<PublicadorRabbitMq>>()));
        else
            services.AddSingleton<IPublicadorEventos, PublicadorNulo>();

        return services;
    }
}
