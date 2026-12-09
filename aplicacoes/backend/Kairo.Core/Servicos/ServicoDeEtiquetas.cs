using FluentValidation;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Etiquetas;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeEtiquetas : IServicoDeEtiquetas
{
    private readonly IRepositorioDeEtiquetas _repositorio;
    private readonly IRepositorioDeEspacosDeTrabalho _repositorioEspacos;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<CriarEtiquetaRequest> _validadorCriacao;
    private readonly IValidator<AtualizarEtiquetaRequest> _validadorAtualizacao;

    public ServicoDeEtiquetas(
        IRepositorioDeEtiquetas repositorio,
        IRepositorioDeEspacosDeTrabalho repositorioEspacos,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<CriarEtiquetaRequest> validadorCriacao,
        IValidator<AtualizarEtiquetaRequest> validadorAtualizacao)
    {
        _repositorio = repositorio;
        _repositorioEspacos = repositorioEspacos;
        _contexto = contexto;
        _relogio = relogio;
        _validadorCriacao = validadorCriacao;
        _validadorAtualizacao = validadorAtualizacao;
    }

    public async Task<IReadOnlyList<EtiquetaResponse>> ObterTodasAsync(
        Guid usuarioId,
        Guid? espacoDeTrabalhoId,
        CancellationToken cancellationToken)
    {
        var etiquetas = await _repositorio.ObterTodasAsync(usuarioId, espacoDeTrabalhoId, cancellationToken);
        return etiquetas.Select(e => e.ParaResponse()).ToList();
    }

    public async Task<EtiquetaResponse> CriarAsync(
        Guid usuarioId,
        CriarEtiquetaRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorCriacao, request, cancellationToken);

        var espacoExiste = await _repositorioEspacos.ExisteAtivoAsync(usuarioId, request.EspacoDeTrabalhoId, cancellationToken);
        if (!espacoExiste)
            throw new ExcecaoNaoEncontrado("Espaco de trabalho nao encontrado.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var etiqueta = new Etiqueta(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            request.EspacoDeTrabalhoId,
            request.Nome,
            request.Cor,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.AdicionarAsync(etiqueta, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return etiqueta.ParaResponse();
    }

    public async Task<EtiquetaResponse?> AtualizarAsync(
        Guid usuarioId,
        Guid id,
        AtualizarEtiquetaRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorAtualizacao, request, cancellationToken);

        var etiqueta = await _repositorio.ObterPorIdAsync(usuarioId, id, cancellationToken);
        if (etiqueta is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != etiqueta.Versao)
            throw new ExcecaoDeConflito("A etiqueta foi alterada em outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        etiqueta.Atualizar(request.Nome, request.Cor, _relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return etiqueta.ParaResponse();
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var etiqueta = await _repositorio.ObterPorIdAsync(usuarioId, id, cancellationToken);
        if (etiqueta is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        etiqueta.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }
}
