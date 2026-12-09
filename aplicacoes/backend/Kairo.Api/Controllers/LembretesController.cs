using Kairo.Core.Comum.Paginacao;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/lembretes")]
public sealed class LembretesController : KairoControllerBase
{
    private readonly IServicoDeLembretes _servico;

    public LembretesController(IServicoDeLembretes servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<LembreteResponse>>> ObterTodosAsync(
        [FromQuery] FiltroDeLembretesRequest filtro,
        CancellationToken cancellationToken)
    {
        var resultado = await _servico.ObterPaginadosAsync(ObterUsuarioId(), filtro, cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LembreteResponse>> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var lembrete = await _servico.ObterPorIdAsync(ObterUsuarioId(), id, cancellationToken);
        if (lembrete is null)
            return NaoEncontrado("Lembrete nao encontrado.");

        return Ok(lembrete);
    }

    [HttpPost]
    public async Task<ActionResult<LembreteResponse>> CriarAsync(
        [FromBody] CriarLembreteRequest request,
        CancellationToken cancellationToken)
    {
        var lembrete = await _servico.CriarAsync(ObterUsuarioId(), request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorIdAsync), new { id = lembrete.Id }, lembrete);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<LembreteResponse>> AtualizarAsync(
        Guid id,
        [FromBody] AtualizarLembreteRequest request,
        CancellationToken cancellationToken)
    {
        var lembrete = await _servico.AtualizarAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (lembrete is null)
            return NaoEncontrado("Lembrete nao encontrado.");

        return Ok(lembrete);
    }

    [HttpPatch("{id:guid}/disparar")]
    public async Task<ActionResult<LembreteResponse>> MarcarComoDisparadoAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var lembrete = await _servico.MarcarComoDisparadoAsync(ObterUsuarioId(), id, cancellationToken);
        if (lembrete is null)
            return NaoEncontrado("Lembrete nao encontrado.");

        return Ok(lembrete);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluido = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluido)
            return NaoEncontrado("Lembrete nao encontrado.");

        return NoContent();
    }
}
