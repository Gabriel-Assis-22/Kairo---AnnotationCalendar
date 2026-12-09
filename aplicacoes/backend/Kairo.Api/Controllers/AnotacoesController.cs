using Kairo.Core.Comum.Paginacao;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/anotacoes")]
public sealed class AnotacoesController : KairoControllerBase
{
    private readonly IServicoDeAnotacoes _servico;

    public AnotacoesController(IServicoDeAnotacoes servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<AnotacaoResponse>>> ObterTodasAsync(
        [FromQuery] FiltroDeAnotacoesRequest filtro,
        CancellationToken cancellationToken)
    {
        var resultado = await _servico.ObterPaginadasAsync(ObterUsuarioId(), filtro, cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AnotacaoResponse>> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var anotacao = await _servico.ObterPorIdAsync(ObterUsuarioId(), id, cancellationToken);
        if (anotacao is null)
            return NaoEncontrado("Anotacao nao encontrada.");

        return Ok(anotacao);
    }

    [HttpPost]
    public async Task<ActionResult<AnotacaoResponse>> CriarAsync(
        [FromBody] CriarAnotacaoRequest request,
        CancellationToken cancellationToken)
    {
        var anotacao = await _servico.CriarAsync(ObterUsuarioId(), request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorIdAsync), new { id = anotacao.Id }, anotacao);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AnotacaoResponse>> AtualizarAsync(
        Guid id,
        [FromBody] AtualizarAnotacaoRequest request,
        CancellationToken cancellationToken)
    {
        var anotacao = await _servico.AtualizarAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (anotacao is null)
            return NaoEncontrado("Anotacao nao encontrada.");

        return Ok(anotacao);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluida = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluida)
            return NaoEncontrado("Anotacao nao encontrada.");

        return NoContent();
    }
}
