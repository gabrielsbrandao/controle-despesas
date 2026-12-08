using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ControleDespesas.Application;

public static class InjecaoAplicacao
{
    public static IServiceCollection AddAplicacao(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        return services;
    }
}
