using Kairo.Core.Comum.Constantes;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Anexos;
using Kairo.Core.Entidades;
using Kairo.Core.Enumeradores;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeAnexos : IServicoDeAnexos
{
    private readonly IRepositorioDeAnexos _repositorio;
    private readonly IArmazenamentoDeArquivos _armazenamento;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly OpcoesArmazenamento _opcoes;

    public ServicoDeAnexos(
        IRepositorioDeAnexos repositorio,
        IArmazenamentoDeArquivos armazenamento,
        KairoDbContext contexto,
        TimeProvider relogio,
        IOptions<OpcoesArmazenamento> opcoes)
    {
        _repositorio = repositorio;
        _armazenamento = armazenamento;
        _contexto = contexto;
        _relogio = relogio;
        _opcoes = opcoes.Value;
    }

    public async Task<IReadOnlyList<AnexoResponse>> ObterPorAlvoAsync(
        Guid usuarioId,
        TipoAlvoAnexo tipoAlvo,
        Guid alvoId,
        CancellationToken cancellationToken)
    {
        var anexos = await _repositorio.ObterPorAlvoAsync(usuarioId, tipoAlvo, alvoId, cancellationToken);
        return anexos.Select(a => a.ParaResponse()).ToList();
    }

    public async Task<AnexoResponse> EnviarAsync(
        Guid usuarioId,
        CriarAnexoMetadadosRequest metadados,
        Stream conteudo,
        CancellationToken cancellationToken)
    {
        if (metadados.TamanhoEmBytes <= 0 || metadados.TamanhoEmBytes > _opcoes.TamanhoMaximoAnexoBytes)
            throw new ExcecaoDeDominio($"O arquivo deve ter entre 1 byte e {_opcoes.TamanhoMaximoAnexoBytes / (1024 * 1024)} MB.");

        var extensao = Path.GetExtension(metadados.NomeOriginal);
        if (string.IsNullOrWhiteSpace(extensao) || !KairoConstantes.ExtensoesAnexoPermitidas.Contains(extensao))
            throw new ExcecaoDeDominio("Tipo de arquivo nao permitido.");

        if (!KairoConstantes.TiposConteudoAnexoPermitidos.Contains(metadados.TipoConteudo))
            throw new ExcecaoDeDominio("Content-Type do anexo nao permitido.");

        await ValidarExistenciaAlvoAsync(usuarioId, metadados.TipoAlvo, metadados.AlvoId, cancellationToken);

        var anexoId = metadados.Id ?? Guid.NewGuid();
        var (caminhoRelativo, hashSha256) = await _armazenamento.SalvarAsync(
            usuarioId, anexoId, extensao, conteudo, cancellationToken);

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var anexo = new Anexo(
            anexoId,
            usuarioId,
            metadados.EspacoDeTrabalhoId,
            metadados.TipoAlvo,
            metadados.AlvoId,
            metadados.NomeOriginal,
            metadados.TipoConteudo,
            metadados.TamanhoEmBytes,
            caminhoRelativo,
            hashSha256,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.AdicionarAsync(anexo, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return anexo.ParaResponse();
    }

    public async Task<DownloadAnexoResultado?> BaixarAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var anexo = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: false, cancellationToken);
        if (anexo is null)
            return null;

        var fluxo = await _armazenamento.AbrirLeituraAsync(anexo.CaminhoArmazenamento, cancellationToken);
        if (fluxo is null)
            return null;

        return new DownloadAnexoResultado(fluxo, anexo.NomeOriginal, anexo.TipoConteudo);
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var anexo = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (anexo is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        anexo.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);
        await _armazenamento.RemoverSeExistirAsync(anexo.CaminhoArmazenamento, cancellationToken);

        return true;
    }

    private async Task ValidarExistenciaAlvoAsync(
        Guid usuarioId,
        TipoAlvoAnexo tipoAlvo,
        Guid alvoId,
        CancellationToken cancellationToken)
    {
        var existe = tipoAlvo switch
        {
            TipoAlvoAnexo.Tarefa => await _contexto.Tarefas.AsNoTracking()
                .AnyAsync(t => t.UsuarioId == usuarioId && t.Id == alvoId && !t.Excluida, cancellationToken),
            TipoAlvoAnexo.Anotacao => await _contexto.Anotacoes.AsNoTracking()
                .AnyAsync(a => a.UsuarioId == usuarioId && a.Id == alvoId && !a.Excluida, cancellationToken),
            TipoAlvoAnexo.Compromisso => await _contexto.Compromissos.AsNoTracking()
                .AnyAsync(c => c.UsuarioId == usuarioId && c.Id == alvoId && !c.Excluido, cancellationToken),
            _ => false
        };

        if (!existe)
            throw new ExcecaoNaoEncontrado("O registro vinculado ao anexo nao foi encontrado.");
    }
}
