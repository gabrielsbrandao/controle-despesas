namespace ControleDespesas.Domain;

public sealed class Comprovante
{
    public Guid Id { get; private set; }
    public Guid DespesaId { get; private set; }
    public string NomeArquivo { get; private set; } = "";
    public string Caminho { get; private set; } = "";
    public string TipoConteudo { get; private set; } = "";
    public DateTimeOffset EnviadoEm { get; private set; }

    private Comprovante()
    {
    }

    public Comprovante(
        Guid id,
        Guid despesaId,
        string nomeArquivo,
        string caminho,
        string tipoConteudo,
        DateTimeOffset enviadoEm)
    {
        if (id == Guid.Empty || despesaId == Guid.Empty)
            throw new RegraDespesaException("O comprovante precisa identificar a despesa.");
        if (string.IsNullOrWhiteSpace(nomeArquivo) || string.IsNullOrWhiteSpace(caminho))
            throw new RegraDespesaException("O comprovante precisa de um arquivo.");

        Id = id;
        DespesaId = despesaId;
        NomeArquivo = nomeArquivo.Trim();
        Caminho = caminho;
        TipoConteudo = string.IsNullOrWhiteSpace(tipoConteudo) ? "application/octet-stream" : tipoConteudo;
        EnviadoEm = enviadoEm;
    }
}
