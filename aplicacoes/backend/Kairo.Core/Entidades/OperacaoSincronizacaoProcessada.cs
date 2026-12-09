using Kairo.Core.Enumeradores;

namespace Kairo.Core.Entidades;

public sealed class OperacaoSincronizacaoProcessada
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid IdOperacao { get; private set; }
    public string DispositivoId { get; private set; } = string.Empty;
    public TipoEntidadeSincronizacao TipoEntidade { get; private set; }
    public Guid EntidadeId { get; private set; }
    public EstadoSincronizacaoOperacao Estado { get; private set; }
    public string ResultadoJson { get; private set; } = string.Empty;
    public DateTimeOffset ProcessadaEm { get; private set; }

    private OperacaoSincronizacaoProcessada()
    {
    }

    public OperacaoSincronizacaoProcessada(
        Guid usuarioId,
        Guid idOperacao,
        string dispositivoId,
        TipoEntidadeSincronizacao tipoEntidade,
        Guid entidadeId,
        EstadoSincronizacaoOperacao estado,
        string resultadoJson,
        DateTimeOffset processadaEm)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        IdOperacao = idOperacao;
        DispositivoId = string.IsNullOrWhiteSpace(dispositivoId) ? "desconhecido" : dispositivoId.Trim();
        TipoEntidade = tipoEntidade;
        EntidadeId = entidadeId;
        Estado = estado;
        ResultadoJson = resultadoJson;
        ProcessadaEm = processadaEm;
    }
}
