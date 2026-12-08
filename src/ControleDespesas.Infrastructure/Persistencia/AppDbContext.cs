using ControleDespesas.Domain;
using ControleDespesas.Infrastructure.Identidade;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ControleDespesas.Infrastructure.Persistencia;

public sealed class AppDbContext : IdentityDbContext<Usuario, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> opcoes) : base(opcoes)
    {
    }

    public DbSet<Despesa> Despesas => Set<Despesa>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Comprovante> Comprovantes => Set<Comprovante>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
