using Kairo.Core.DTOs.EspacosDeTrabalho;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/espacos-de-trabalho")]
public sealed class EspacosDeTrabalhoController : KairoControllerBase
{
    private readonly IServicoDeEspacosDeTrabalho _servico;

    public EspacosDeTrabalhoController(IServicoDeEspacosDeTrabalho servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EspacoDeTrabalhoResponse>>> ObterTodosAsync(
        CancellationToken cancellationToken)
    {
        var espacos = await _servico.ObterTodosAsync(ObterUsuarioId(), cancellationToken);
        return Ok(espacos);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EspacoDeTrabalhoResponse>> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var espaco = await _servico.ObterPorIdAsync(ObterUsuarioId(), id, cancellationToken);
        if (espaco is null)
            return NaoEncontrado("Espaco de trabalho nao encontrado.");

        return Ok(espaco);
    }

    [HttpPost]
    public async Task<ActionResult<EspacoDeTrabalhoResponse>> CriarAsync(
        [FromBody] CriarEspacoDeTrabalhoRequest request,
        CancellationToken cancellationToken)
    {
        var espaco = await _servico.CriarAsync(ObterUsuarioId(), request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorIdAsync), new { id = espaco.Id }, espaco);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EspacoDeTrabalhoResponse>> AtualizarAsync(
        Guid id,
        [FromBody] AtualizarEspacoDeTrabalhoRequest request,
        CancellationToken cancellationToken)
    {
        var espaco = await _servico.AtualizarAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (espaco is null)
            return NaoEncontrado("Espaco de trabalho nao encontrado.");

        return Ok(espaco);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluido = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluido)
            return NaoEncontrado("Espaco de trabalho nao encontrado.");

        return NoContent();
    }
}
