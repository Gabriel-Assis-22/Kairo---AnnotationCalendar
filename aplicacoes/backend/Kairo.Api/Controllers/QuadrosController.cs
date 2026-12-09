using Kairo.Core.DTOs.Quadros;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/quadros")]
public sealed class QuadrosController : KairoControllerBase
{
    private readonly IServicoDeQuadros _servico;

    public QuadrosController(IServicoDeQuadros servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<QuadroResponse>>> ObterTodosAsync(
        [FromQuery] Guid? espacoDeTrabalhoId,
        CancellationToken cancellationToken)
    {
        var quadros = await _servico.ObterTodosAsync(ObterUsuarioId(), espacoDeTrabalhoId, cancellationToken);
        return Ok(quadros);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<QuadroResponse>> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var quadro = await _servico.ObterPorIdAsync(ObterUsuarioId(), id, cancellationToken);
        if (quadro is null)
            return NaoEncontrado("Quadro nao encontrado.");

        return Ok(quadro);
    }

    [HttpPost]
    public async Task<ActionResult<QuadroResponse>> CriarAsync(
        [FromBody] CriarQuadroRequest request,
        CancellationToken cancellationToken)
    {
        var quadro = await _servico.CriarAsync(ObterUsuarioId(), request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorIdAsync), new { id = quadro.Id }, quadro);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<QuadroResponse>> AtualizarAsync(
        Guid id,
        [FromBody] AtualizarQuadroRequest request,
        CancellationToken cancellationToken)
    {
        var quadro = await _servico.AtualizarAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (quadro is null)
            return NaoEncontrado("Quadro nao encontrado.");

        return Ok(quadro);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluido = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluido)
            return NaoEncontrado("Quadro nao encontrado.");

        return NoContent();
    }

    [HttpPost("{quadroId:guid}/colunas")]
    public async Task<ActionResult<ColunaResponse>> AdicionarColunaAsync(
        Guid quadroId,
        [FromBody] CriarColunaRequest request,
        CancellationToken cancellationToken)
    {
        var coluna = await _servico.AdicionarColunaAsync(ObterUsuarioId(), quadroId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, coluna);
    }

    [HttpPut("{quadroId:guid}/colunas/{colunaId:guid}")]
    public async Task<ActionResult<ColunaResponse>> AtualizarColunaAsync(
        Guid quadroId,
        Guid colunaId,
        [FromBody] AtualizarColunaRequest request,
        CancellationToken cancellationToken)
    {
        var coluna = await _servico.AtualizarColunaAsync(ObterUsuarioId(), quadroId, colunaId, request, cancellationToken);
        if (coluna is null)
            return NaoEncontrado("Coluna nao encontrada.");

        return Ok(coluna);
    }

    [HttpDelete("{quadroId:guid}/colunas/{colunaId:guid}")]
    public async Task<IActionResult> ExcluirColunaAsync(
        Guid quadroId,
        Guid colunaId,
        CancellationToken cancellationToken)
    {
        var excluida = await _servico.ExcluirColunaAsync(ObterUsuarioId(), quadroId, colunaId, cancellationToken);
        if (!excluida)
            return NaoEncontrado("Coluna nao encontrada.");

        return NoContent();
    }
}
