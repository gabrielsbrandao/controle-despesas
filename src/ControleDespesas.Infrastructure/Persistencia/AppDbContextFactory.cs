using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ControleDespesas.Infrastructure.Persistencia;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public const string ConexaoLocal =
        "Server=localhost,1433;Database=ControleDespesas;User Id=sa;Password=Despesas@Dev2026;TrustServerCertificate=True";

    public AppDbContext CreateDbContext(string[] args)
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(ConexaoLocal)
            .Options;
        return new AppDbContext(opcoes);
    }
}
