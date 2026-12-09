using Kairo.Core.Comum.Constantes;
using Kairo.Core.DTOs.Sincronizacao;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/sincronizacao")]
public sealed class SincronizacaoController : KairoControllerBase
{
    private readonly IServicoDeSincronizacao _servico;

    public SincronizacaoController(IServicoDeSincronizacao servico)
    {
        _servico = servico;
    }

    [HttpPost("push")]
    [RequestSizeLimit(4 * 1024 * 1024)]
    public async Task<ActionResult<PushSincronizacaoResponse>> PushAsync(
        [FromBody] PushSincronizacaoRequest request,
        CancellationToken cancellationToken)
    {
        var resposta = await _servico.ProcessarPushAsync(ObterUsuarioId(), request, cancellationToken);
        return Ok(resposta);
    }

    [HttpGet("pull")]
    public async Task<ActionResult<PullSincronizacaoResponse>> PullAsync(
        [FromQuery] long cursor = 0,
        [FromQuery] int limite = KairoConstantes.LimiteItensPull,
        CancellationToken cancellationToken = default)
    {
        var resposta = await _servico.ObterPullAsync(ObterUsuarioId(), Math.Max(0, cursor), limite, cancellationToken);
        return Ok(resposta);
    }
}
