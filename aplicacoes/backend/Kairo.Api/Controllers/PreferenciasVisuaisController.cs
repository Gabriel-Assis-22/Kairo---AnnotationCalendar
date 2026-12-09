using Kairo.Core.DTOs.Preferencias;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/preferencias-visuais")]
public sealed class PreferenciasVisuaisController : KairoControllerBase
{
    private readonly IServicoDePreferenciasVisuais _servico;

    public PreferenciasVisuaisController(IServicoDePreferenciasVisuais servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<PreferenciaVisualResponse>> ObterAsync(CancellationToken cancellationToken)
    {
        var preferencias = await _servico.ObterAsync(ObterUsuarioId(), cancellationToken);
        return Ok(preferencias);
    }

    [HttpPut]
    public async Task<ActionResult<PreferenciaVisualResponse>> AtualizarAsync(
        [FromBody] AtualizarPreferenciaVisualRequest request,
        CancellationToken cancellationToken)
    {
        var preferencias = await _servico.AtualizarAsync(ObterUsuarioId(), request, cancellationToken);
        return Ok(preferencias);
    }
}
