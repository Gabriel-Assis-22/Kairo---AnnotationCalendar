using Kairo.Core.DTOs.Etiquetas;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/etiquetas")]
public sealed class EtiquetasController : KairoControllerBase
{
    private readonly IServicoDeEtiquetas _servico;

    public EtiquetasController(IServicoDeEtiquetas servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EtiquetaResponse>>> ObterTodasAsync(
        [FromQuery] Guid? espacoDeTrabalhoId,
        CancellationToken cancellationToken)
    {
        var etiquetas = await _servico.ObterTodasAsync(ObterUsuarioId(), espacoDeTrabalhoId, cancellationToken);
        return Ok(etiquetas);
    }

    [HttpPost]
    public async Task<ActionResult<EtiquetaResponse>> CriarAsync(
        [FromBody] CriarEtiquetaRequest request,
        CancellationToken cancellationToken)
    {
        var etiqueta = await _servico.CriarAsync(ObterUsuarioId(), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, etiqueta);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EtiquetaResponse>> AtualizarAsync(
        Guid id,
        [FromBody] AtualizarEtiquetaRequest request,
        CancellationToken cancellationToken)
    {
        var etiqueta = await _servico.AtualizarAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (etiqueta is null)
            return NaoEncontrado("Etiqueta nao encontrada.");

        return Ok(etiqueta);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluida = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluida)
            return NaoEncontrado("Etiqueta nao encontrada.");

        return NoContent();
    }
}
