using Kairo.Core.Comum.Constantes;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.Entidades;

public sealed class PreferenciaVisual
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public TemaVisual Tema { get; private set; } = TemaVisual.Sistema;
    public EstiloDeSuperficie EstiloDeSuperficie { get; private set; } = EstiloDeSuperficie.Padrao;
    public string PaletaId { get; private set; } = KairoConstantes.PaletaPadrao;
    public bool EfeitosReduzidos { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }

    private PreferenciaVisual()
    {
    }

    public PreferenciaVisual(Guid usuarioId, DateTimeOffset agora, long sequencia)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        Tema = TemaVisual.Sistema;
        EstiloDeSuperficie = EstiloDeSuperficie.Padrao;
        PaletaId = KairoConstantes.PaletaPadrao;
        EfeitosReduzidos = false;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(
        TemaVisual tema,
        EstiloDeSuperficie estiloDeSuperficie,
        string paletaId,
        bool efeitosReduzidos,
        DateTimeOffset agora,
        long sequencia)
    {
        var paletaNormalizada = string.IsNullOrWhiteSpace(paletaId)
            ? KairoConstantes.PaletaPadrao
            : paletaId.Trim().ToLowerInvariant();

        if (!KairoConstantes.PaletasPermitidas.Contains(paletaNormalizada))
            throw new ExcecaoDeDominio("A paleta visual selecionada nao e valida.");

        Tema = tema;
        EstiloDeSuperficie = estiloDeSuperficie;
        PaletaId = paletaNormalizada;
        EfeitosReduzidos = efeitosReduzidos;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }
}
