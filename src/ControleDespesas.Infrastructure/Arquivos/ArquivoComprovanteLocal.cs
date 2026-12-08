using ControleDespesas.Application.Abstracoes;
using ControleDespesas.Application.Excecoes;

namespace ControleDespesas.Infrastructure.Arquivos;

public sealed class ArquivoComprovanteLocal : IArquivoComprovante
{
    private readonly string _pasta;

    public ArquivoComprovanteLocal(string pasta) => _pasta = pasta;

    public async Task<string> SalvarAsync(Guid despesaId, string nomeArquivo, Stream conteudo, CancellationToken cancelamento)
    {
        var destino = Path.Combine(_pasta, despesaId.ToString("N"));
        Directory.CreateDirectory(destino);
        var nome = $"{Guid.NewGuid():N}{Path.GetExtension(nomeArquivo)}";
        var fisico = Path.Combine(destino, nome);
        await using var arquivo = File.Create(fisico);
        await conteudo.CopyToAsync(arquivo, cancelamento);
        return Path.GetRelativePath(_pasta, fisico);
    }

    public Task<Stream> AbrirAsync(string caminho, CancellationToken cancelamento)
    {
        var fisico = Path.GetFullPath(Path.Combine(_pasta, caminho));
        var raiz = Path.GetFullPath(_pasta);
        if (!fisico.StartsWith(raiz, StringComparison.OrdinalIgnoreCase) || !File.Exists(fisico))
            throw new NaoEncontradoException("Comprovante não encontrado.");

        Stream conteudo = File.OpenRead(fisico);
        return Task.FromResult(conteudo);
    }
}
