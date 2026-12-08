using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Application.Despesas;
using ControleDespesas.Domain;
using Microsoft.EntityFrameworkCore;

namespace ControleDespesas.Infrastructure.Persistencia;

public sealed class DespesaRepositorio : IDespesaRepositorio
{
    private readonly AppDbContext _contexto;

    public DespesaRepositorio(AppDbContext contexto) => _contexto = contexto;

    public Task AdicionarAsync(Despesa despesa, CancellationToken cancelamento) =>
        _contexto.Despesas.AddAsync(despesa, cancelamento).AsTask();

    public Task<Despesa?> ObterAsync(Guid id, CancellationToken cancelamento) =>
        _contexto.Despesas.Include(d => d.Comprovantes).FirstOrDefaultAsync(d => d.Id == id, cancelamento);
}

public sealed class ConsultaDespesas : IConsultaDespesas
{
    private readonly AppDbContext _contexto;

    public ConsultaDespesas(AppDbContext contexto) => _contexto = contexto;

    public async Task<IReadOnlyList<DespesaItem>> ListarPorColaboradorAsync(Guid colaboradorId, CancellationToken cancelamento) =>
        await Projetar(_contexto.Despesas.Where(d => d.ColaboradorId == colaboradorId)).ToListAsync(cancelamento);

    public Task<DespesaItem?> ObterItemAsync(Guid id, CancellationToken cancelamento) =>
        Projetar(_contexto.Despesas.Where(d => d.Id == id)).FirstOrDefaultAsync(cancelamento);

    public async Task<IReadOnlyList<DespesaItem>> ListarPorStatusAsync(StatusDespesa status, CancellationToken cancelamento) =>
        await Projetar(_contexto.Despesas.Where(d => d.Status == status)).ToListAsync(cancelamento);

    private IQueryable<DespesaItem> Projetar(IQueryable<Despesa> despesas) =>
        from despesa in despesas.AsNoTracking()
        join categoria in _contexto.Categorias.AsNoTracking() on despesa.CategoriaId equals categoria.Id
        orderby despesa.CriadaEm descending
        select new DespesaItem(
            despesa.Id,
            despesa.ColaboradorId,
            despesa.CategoriaId,
            categoria.Nome,
            despesa.Descricao,
            despesa.Valor,
            despesa.DataCompetencia,
            despesa.Status,
            despesa.MotivoRecusa,
            despesa.Comprovantes.Count);
}

public sealed class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly AppDbContext _contexto;

    public CategoriaRepositorio(AppDbContext contexto) => _contexto = contexto;

    public Task<bool> ExisteAsync(Guid id, CancellationToken cancelamento) =>
        _contexto.Categorias.AnyAsync(c => c.Id == id, cancelamento);

    public async Task<IReadOnlyList<CategoriaItem>> ListarAsync(CancellationToken cancelamento) =>
        await _contexto.Categorias.AsNoTracking()
            .OrderBy(c => c.Nome)
            .Select(c => new CategoriaItem(c.Id, c.Nome))
            .ToListAsync(cancelamento);

    public async Task<IReadOnlyDictionary<Guid, string>> NomesAsync(CancellationToken cancelamento) =>
        await _contexto.Categorias.AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.Nome, cancelamento);
}

public sealed class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly AppDbContext _contexto;

    public UnidadeDeTrabalho(AppDbContext contexto) => _contexto = contexto;

    public Task SalvarAsync(CancellationToken cancelamento) =>
        _contexto.SaveChangesAsync(cancelamento);
}
