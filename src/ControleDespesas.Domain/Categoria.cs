namespace ControleDespesas.Domain;

public sealed class Categoria
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = "";

    private Categoria()
    {
    }

    public Categoria(Guid id, string nome)
    {
        if (id == Guid.Empty)
            throw new RegraDespesaException("A categoria precisa de um identificador.");
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraDespesaException("A categoria precisa de um nome.");

        Id = id;
        Nome = nome.Trim();
    }
}
