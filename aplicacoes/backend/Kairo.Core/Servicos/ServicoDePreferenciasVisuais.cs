using FluentValidation;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Preferencias;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDePreferenciasVisuais : IServicoDePreferenciasVisuais
{
    private readonly IRepositorioDePreferenciasVisuais _repositorio;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<AtualizarPreferenciaVisualRequest> _validador;

    public ServicoDePreferenciasVisuais(
        IRepositorioDePreferenciasVisuais repositorio,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<AtualizarPreferenciaVisualRequest> validador)
    {
        _repositorio = repositorio;
        _contexto = contexto;
        _relogio = relogio;
        _validador = validador;
    }

    public async Task<PreferenciaVisualResponse> ObterAsync(Guid usuarioId, CancellationToken cancellationToken)
    {
        var preferencia = await _repositorio.ObterPorUsuarioAsync(usuarioId, rastrear: false, cancellationToken);
        if (preferencia is not null)
            return preferencia.ParaResponse();

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var nova = new PreferenciaVisual(usuarioId, _relogio.GetUtcNow(), sequencia);
        await _repositorio.AdicionarAsync(nova, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return nova.ParaResponse();
    }

    public async Task<PreferenciaVisualResponse> AtualizarAsync(
        Guid usuarioId,
        AtualizarPreferenciaVisualRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validador, request, cancellationToken);

        var agora = _relogio.GetUtcNow();
        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var preferencia = await _repositorio.ObterPorUsuarioAsync(usuarioId, rastrear: true, cancellationToken);

        if (preferencia is null)
        {
            preferencia = new PreferenciaVisual(usuarioId, agora, sequencia);
            preferencia.Atualizar(
                request.Tema,
                request.EstiloDeSuperficie,
                request.PaletaId,
                request.EfeitosReduzidos,
                agora,
                sequencia);
            await _repositorio.AdicionarAsync(preferencia, cancellationToken);
        }
        else
        {
            preferencia.Atualizar(
                request.Tema,
                request.EstiloDeSuperficie,
                request.PaletaId,
                request.EfeitosReduzidos,
                agora,
                sequencia);
        }

        await _repositorio.SalvarAlteracoesAsync(cancellationToken);
        return preferencia.ParaResponse();
    }
}
