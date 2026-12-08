using ControleDespesas.Domain;
using ControleDespesas.Infrastructure.Identidade;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleDespesas.Infrastructure.Persistencia;

public sealed class DespesaConfig : IEntityTypeConfiguration<Despesa>
{
    public void Configure(EntityTypeBuilder<Despesa> builder)
    {
        builder.ToTable("Despesas");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Descricao).HasMaxLength(400).IsRequired();
        builder.Property(d => d.Valor).HasPrecision(18, 2);
        builder.Property(d => d.DataCompetencia).HasColumnType("date");
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.MotivoRecusa).HasMaxLength(400);
        builder.HasMany(d => d.Comprovantes)
            .WithOne()
            .HasForeignKey(c => c.DespesaId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(d => d.Comprovantes)
            .HasField("_comprovantes")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ComprovanteConfig : IEntityTypeConfiguration<Comprovante>
{
    public void Configure(EntityTypeBuilder<Comprovante> builder)
    {
        builder.ToTable("Comprovantes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.NomeArquivo).HasMaxLength(260).IsRequired();
        builder.Property(c => c.Caminho).HasMaxLength(500).IsRequired();
        builder.Property(c => c.TipoConteudo).HasMaxLength(120).IsRequired();
    }
}

public sealed class CategoriaConfig : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Nome).HasMaxLength(80).IsRequired();
    }
}

public sealed class UsuarioConfig : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.Property(u => u.Nome).HasMaxLength(120).IsRequired();
    }
}
