using Kairo.Core.Comum.Excecoes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog.Context;

namespace Kairo.Api.Middlewares;

public sealed class CorrelacaoEExcecaoMiddleware
{
    public const string CabecalhoCorrelacao = "X-Correlation-Id";

    private readonly RequestDelegate _proximo;
    private readonly ILogger<CorrelacaoEExcecaoMiddleware> _logger;

    public CorrelacaoEExcecaoMiddleware(
        RequestDelegate proximo,
        ILogger<CorrelacaoEExcecaoMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        var correlacaoId = contexto.Request.Headers[CabecalhoCorrelacao].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlacaoId) || correlacaoId.Length > 64)
            correlacaoId = Guid.NewGuid().ToString("N");

        contexto.TraceIdentifier = correlacaoId;
        contexto.Response.Headers[CabecalhoCorrelacao] = correlacaoId;

        using (LogContext.PushProperty("CorrelationId", correlacaoId))
        {
            try
            {
                await _proximo(contexto);
            }
            catch (Exception ex)
            {
                await TratarExcecaoAsync(contexto, ex, correlacaoId);
            }
        }
    }

    private async Task TratarExcecaoAsync(HttpContext contexto, Exception excecao, string correlacaoId)
    {
        var (status, titulo, detalhe, erros) = excecao switch
        {
            ExcecaoDeValidacao validacao => (
                StatusCodes.Status400BadRequest,
                "Dados invalidos.",
                validacao.Message,
                validacao.Erros),
            ExcecaoNaoAutorizado naoAutorizado => (
                StatusCodes.Status401Unauthorized,
                "Nao autenticado.",
                naoAutorizado.Message,
                null),
            ExcecaoNaoEncontrado naoEncontrado => (
                StatusCodes.Status404NotFound,
                "Recurso nao encontrado.",
                naoEncontrado.Message,
                null),
            ExcecaoDeConflito conflito => (
                StatusCodes.Status409Conflict,
                "Conflito de versao ou sincronizacao.",
                conflito.Message,
                null),
            DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict,
                "Conflito de concorrencia.",
                "O registro foi modificado simultaneamente. Atualize os dados e tente novamente.",
                null),
            ExcecaoDeDominio dominio => (
                StatusCodes.Status422UnprocessableEntity,
                "Regra de negocio impede o processamento.",
                dominio.Message,
                null),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Erro interno inesperado.",
                "Ocorreu uma falha ao processar a solicitacao. Informe o codigo de correlacao se o problema persistir.",
                null)
        };

        if (status >= 500)
        {
            _logger.LogError(
                excecao,
                "Erro inesperado na requisicao {Metodo} {Caminho}. CorrelationId={CorrelationId}",
                contexto.Request.Method,
                contexto.Request.Path,
                correlacaoId);
        }
        else
        {
            _logger.LogWarning(
                "Requisicao finalizada com status {Status} em {Metodo} {Caminho}: {Mensagem}",
                status,
                contexto.Request.Method,
                contexto.Request.Path,
                excecao.Message);
        }

        contexto.Response.StatusCode = status;
        contexto.Response.ContentType = "application/problem+json";

        if (erros is not null)
        {
            var problemValidacao = new ValidationProblemDetails(
                erros.ToDictionary(kv => kv.Key, kv => kv.Value))
            {
                Status = status,
                Title = titulo,
                Detail = detalhe,
                Instance = contexto.Request.Path
            };
            problemValidacao.Extensions["correlationId"] = correlacaoId;
            await contexto.Response.WriteAsJsonAsync(problemValidacao);
            return;
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = detalhe,
            Instance = contexto.Request.Path
        };
        problem.Extensions["correlationId"] = correlacaoId;

        await contexto.Response.WriteAsJsonAsync(problem);
    }
}
