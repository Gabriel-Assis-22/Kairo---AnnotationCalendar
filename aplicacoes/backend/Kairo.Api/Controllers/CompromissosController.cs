using Kairo.Core.Comum.Paginacao;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/compromissos")]
public sealed class CompromissosController : KairoControllerBase
{
    private readonly IServicoDeCompromissos _servico;

    public CompromissosController(IServicoDeCompromissos servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<CompromissoResponse>>> ObterTodosAsync(
        [FromQuery] FiltroDeCompromissosRequest filtro,
        CancellationToken cancellationToken)
    {
        var resultado = await _servico.ObterPaginadosAsync(ObterUsuarioId(), filtro, cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CompromissoResponse>> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var compromisso = await _servico.ObterPorIdAsync(ObterUsuarioId(), id, cancellationToken);
        if (compromisso is null)
            return NaoEncontrado("Compromisso nao encontrado.");

        return Ok(compromisso);
    }

    [HttpPost]
    public async Task<ActionResult<CompromissoResponse>> CriarAsync(
        [FromBody] CriarCompromissoRequest request,
        CancellationToken cancellationToken)
    {
        var compromisso = await _servico.CriarAsync(ObterUsuarioId(), request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorIdAsync), new { id = compromisso.Id }, compromisso);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CompromissoResponse>> AtualizarAsync(
        Guid id,
        [FromBody] AtualizarCompromissoRequest request,
        CancellationToken cancellationToken)
    {
        var compromisso = await _servico.AtualizarAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (compromisso is null)
            return NaoEncontrado("Compromisso nao encontrado.");

        return Ok(compromisso);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluido = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluido)
            return NaoEncontrado("Compromisso nao encontrado.");

        return NoContent();
    }
}
