using Kairo.Core.Comum.Paginacao;
using Kairo.Core.DTOs.Anexos;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.DTOs.Autenticacao;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.DTOs.EspacosDeTrabalho;
using Kairo.Core.DTOs.Etiquetas;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.DTOs.Preferencias;
using Kairo.Core.DTOs.Quadros;
using Kairo.Core.DTOs.Sincronizacao;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.Interfaces.Servicos;

public interface IServicoDeEmail
{
    Task EnviarRecuperacaoDeSenhaAsync(string emailDestino, string nomeUsuario, string tokenRecuperacao, CancellationToken cancellationToken);
}

public interface IArmazenamentoDeArquivos
{
    Task<(string CaminhoRelativo, string HashSha256)> SalvarAsync(
        Guid usuarioId,
        Guid anexoId,
        string extensao,
        Stream conteudo,
        CancellationToken cancellationToken);

    Task<Stream?> AbrirLeituraAsync(string caminhoRelativo, CancellationToken cancellationToken);
    Task RemoverSeExistirAsync(string caminhoRelativo, CancellationToken cancellationToken);
}

public interface IServicoDeAutenticacao
{
    Task<AutenticacaoResponse> RegistrarAsync(RegistrarUsuarioRequest request, bool retornarRefreshNoCorpo, CancellationToken cancellationToken);
    Task<AutenticacaoResponse> LoginAsync(LoginRequest request, bool retornarRefreshNoCorpo, CancellationToken cancellationToken);
    Task<AutenticacaoResponse> RenovarTokenAsync(string refreshToken, string? dispositivoId, bool retornarRefreshNoCorpo, CancellationToken cancellationToken);
    Task LogoutAsync(Guid usuarioId, string? refreshToken, CancellationToken cancellationToken);
    Task SolicitarRecuperacaoDeSenhaAsync(SolicitarRecuperacaoSenhaRequest request, CancellationToken cancellationToken);
    Task RedefinirSenhaAsync(RedefinirSenhaRequest request, CancellationToken cancellationToken);
    Task<UsuarioResumoResponse?> ObterPerfilAsync(Guid usuarioId, CancellationToken cancellationToken);
    Task<UsuarioResumoResponse> AtualizarPerfilAsync(Guid usuarioId, AtualizarPerfilRequest request, CancellationToken cancellationToken);
}

public interface IServicoDeEspacosDeTrabalho
{
    Task<IReadOnlyList<EspacoDeTrabalhoResponse>> ObterTodosAsync(Guid usuarioId, CancellationToken cancellationToken);
    Task<EspacoDeTrabalhoResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<EspacoDeTrabalhoResponse> CriarAsync(Guid usuarioId, CriarEspacoDeTrabalhoRequest request, CancellationToken cancellationToken);
    Task<EspacoDeTrabalhoResponse?> AtualizarAsync(Guid usuarioId, Guid id, AtualizarEspacoDeTrabalhoRequest request, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
}

public interface IServicoDeTarefas
{
    Task<ResultadoPaginado<TarefaResponse>> ObterPaginadasAsync(Guid usuarioId, FiltroDeTarefasRequest filtro, CancellationToken cancellationToken);
    Task<TarefaResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<TarefaResponse> CriarAsync(Guid usuarioId, CriarTarefaRequest request, CancellationToken cancellationToken);
    Task<TarefaResponse?> AtualizarAsync(Guid usuarioId, Guid id, AtualizarTarefaRequest request, CancellationToken cancellationToken);
    Task<TarefaResponse?> MarcarComoConcluidaAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<TarefaResponse?> ReabrirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<TarefaResponse?> MoverNoQuadroAsync(Guid usuarioId, Guid id, MoverTarefaQuadroRequest request, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
}

public interface IServicoDeEtiquetas
{
    Task<IReadOnlyList<EtiquetaResponse>> ObterTodasAsync(Guid usuarioId, Guid? espacoDeTrabalhoId, CancellationToken cancellationToken);
    Task<EtiquetaResponse> CriarAsync(Guid usuarioId, CriarEtiquetaRequest request, CancellationToken cancellationToken);
    Task<EtiquetaResponse?> AtualizarAsync(Guid usuarioId, Guid id, AtualizarEtiquetaRequest request, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
}

public interface IServicoDeQuadros
{
    Task<IReadOnlyList<QuadroResponse>> ObterTodosAsync(Guid usuarioId, Guid? espacoDeTrabalhoId, CancellationToken cancellationToken);
    Task<QuadroResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<QuadroResponse> CriarAsync(Guid usuarioId, CriarQuadroRequest request, CancellationToken cancellationToken);
    Task<QuadroResponse?> AtualizarAsync(Guid usuarioId, Guid id, AtualizarQuadroRequest request, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<ColunaResponse> AdicionarColunaAsync(Guid usuarioId, Guid quadroId, CriarColunaRequest request, CancellationToken cancellationToken);
    Task<ColunaResponse?> AtualizarColunaAsync(Guid usuarioId, Guid quadroId, Guid colunaId, AtualizarColunaRequest request, CancellationToken cancellationToken);
    Task<bool> ExcluirColunaAsync(Guid usuarioId, Guid quadroId, Guid colunaId, CancellationToken cancellationToken);
}

public interface IServicoDeCompromissos
{
    Task<ResultadoPaginado<CompromissoResponse>> ObterPaginadosAsync(Guid usuarioId, FiltroDeCompromissosRequest filtro, CancellationToken cancellationToken);
    Task<CompromissoResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<CompromissoResponse> CriarAsync(Guid usuarioId, CriarCompromissoRequest request, CancellationToken cancellationToken);
    Task<CompromissoResponse?> AtualizarAsync(Guid usuarioId, Guid id, AtualizarCompromissoRequest request, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
}

public interface IServicoDeAnotacoes
{
    Task<ResultadoPaginado<AnotacaoResponse>> ObterPaginadasAsync(Guid usuarioId, FiltroDeAnotacoesRequest filtro, CancellationToken cancellationToken);
    Task<AnotacaoResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<AnotacaoResponse> CriarAsync(Guid usuarioId, CriarAnotacaoRequest request, CancellationToken cancellationToken);
    Task<AnotacaoResponse?> AtualizarAsync(Guid usuarioId, Guid id, AtualizarAnotacaoRequest request, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
}

public interface IServicoDeLembretes
{
    Task<ResultadoPaginado<LembreteResponse>> ObterPaginadosAsync(Guid usuarioId, FiltroDeLembretesRequest filtro, CancellationToken cancellationToken);
    Task<LembreteResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<LembreteResponse> CriarAsync(Guid usuarioId, CriarLembreteRequest request, CancellationToken cancellationToken);
    Task<LembreteResponse?> AtualizarAsync(Guid usuarioId, Guid id, AtualizarLembreteRequest request, CancellationToken cancellationToken);
    Task<LembreteResponse?> MarcarComoDisparadoAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
}

public interface IServicoDeAnexos
{
    Task<IReadOnlyList<AnexoResponse>> ObterPorAlvoAsync(Guid usuarioId, TipoAlvoAnexo tipoAlvo, Guid alvoId, CancellationToken cancellationToken);
    Task<AnexoResponse> EnviarAsync(Guid usuarioId, CriarAnexoMetadadosRequest metadados, Stream conteudo, CancellationToken cancellationToken);
    Task<DownloadAnexoResultado?> BaixarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
}

public interface IServicoDePreferenciasVisuais
{
    Task<PreferenciaVisualResponse> ObterAsync(Guid usuarioId, CancellationToken cancellationToken);
    Task<PreferenciaVisualResponse> AtualizarAsync(Guid usuarioId, AtualizarPreferenciaVisualRequest request, CancellationToken cancellationToken);
}

public interface IServicoDeSincronizacao
{
    Task<PushSincronizacaoResponse> ProcessarPushAsync(Guid usuarioId, PushSincronizacaoRequest request, CancellationToken cancellationToken);
    Task<PullSincronizacaoResponse> ObterPullAsync(Guid usuarioId, long cursor, int limite, CancellationToken cancellationToken);
}
