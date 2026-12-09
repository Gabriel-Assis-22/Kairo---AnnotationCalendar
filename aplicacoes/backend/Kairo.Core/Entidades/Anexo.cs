using Kairo.Core.Comum.Constantes;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.Entidades;

public sealed class Anexo
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid EspacoDeTrabalhoId { get; private set; }
    public TipoAlvoAnexo TipoAlvo { get; private set; }
    public Guid AlvoId { get; private set; }
    public string NomeOriginal { get; private set; } = string.Empty;
    public string TipoConteudo { get; private set; } = string.Empty;
    public long TamanhoEmBytes { get; private set; }
    public string CaminhoArmazenamento { get; private set; } = string.Empty;
    public string HashSha256 { get; private set; } = string.Empty;
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluido { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    private Anexo()
    {
    }

    public Anexo(
        Guid id,
        Guid usuarioId,
        Guid espacoDeTrabalhoId,
        TipoAlvoAnexo tipoAlvo,
        Guid alvoId,
        string nomeOriginal,
        string tipoConteudo,
        long tamanhoEmBytes,
        string caminhoArmazenamento,
        string hashSha256,
        DateTimeOffset agora,
        long sequencia)
    {
        if (alvoId == Guid.Empty)
            throw new ExcecaoDeDominio("O registro de destino do anexo e obrigatorio.");

        if (string.IsNullOrWhiteSpace(nomeOriginal))
            throw new ExcecaoDeDominio("O nome do arquivo e obrigatorio.");

        if (tamanhoEmBytes <= 0 || tamanhoEmBytes > KairoConstantes.TamanhoMaximoAnexoBytes)
            throw new ExcecaoDeDominio("O tamanho do anexo excede o limite permitido.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        EspacoDeTrabalhoId = espacoDeTrabalhoId;
        TipoAlvo = tipoAlvo;
        AlvoId = alvoId;
        NomeOriginal = Path.GetFileName(nomeOriginal.Trim());
        TipoConteudo = tipoConteudo.Trim().ToLowerInvariant();
        TamanhoEmBytes = tamanhoEmBytes;
        CaminhoArmazenamento = caminhoArmazenamento;
        HashSha256 = hashSha256;
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void ExcluirLogicamente(DateTimeOffset agora, long sequencia)
    {
        if (Excluido)
            return;

        Excluido = true;
        DataDeExclusao = agora;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }
}
