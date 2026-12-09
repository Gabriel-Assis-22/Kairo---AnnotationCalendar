using Kairo.Core.Comum.Paginacao;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tarefas")]
public sealed class TarefasController : KairoControllerBase
{
    private readonly IServicoDeTarefas _servico;

    public TarefasController(IServicoDeTarefas servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<TarefaResponse>>> ObterTodasAsync(
        [FromQuery] FiltroDeTarefasRequest filtro,
        CancellationToken cancellationToken)
    {
        var resultado = await _servico.ObterPaginadasAsync(ObterUsuarioId(), filtro, cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TarefaResponse>> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tarefa = await _servico.ObterPorIdAsync(ObterUsuarioId(), id, cancellationToken);
        if (tarefa is null)
            return NaoEncontrado("Tarefa nao encontrada.");

        return Ok(tarefa);
    }

    [HttpPost]
    public async Task<ActionResult<TarefaResponse>> CriarAsync(
        [FromBody] CriarTarefaRequest request,
        CancellationToken cancellationToken)
    {
        var tarefa = await _servico.CriarAsync(ObterUsuarioId(), request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorIdAsync), new { id = tarefa.Id }, tarefa);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TarefaResponse>> AtualizarAsync(
        Guid id,
        [FromBody] AtualizarTarefaRequest request,
        CancellationToken cancellationToken)
    {
        var tarefa = await _servico.AtualizarAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (tarefa is null)
            return NaoEncontrado("Tarefa nao encontrada.");

        return Ok(tarefa);
    }

    [HttpPatch("{id:guid}/concluir")]
    public async Task<ActionResult<TarefaResponse>> MarcarComoConcluidaAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tarefa = await _servico.MarcarComoConcluidaAsync(ObterUsuarioId(), id, cancellationToken);
        if (tarefa is null)
            return NaoEncontrado("Tarefa nao encontrada.");

        return Ok(tarefa);
    }

    [HttpPatch("{id:guid}/reabrir")]
    public async Task<ActionResult<TarefaResponse>> ReabrirAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tarefa = await _servico.ReabrirAsync(ObterUsuarioId(), id, cancellationToken);
        if (tarefa is null)
            return NaoEncontrado("Tarefa nao encontrada.");

        return Ok(tarefa);
    }

    [HttpPatch("{id:guid}/mover")]
    public async Task<ActionResult<TarefaResponse>> MoverNoQuadroAsync(
        Guid id,
        [FromBody] MoverTarefaQuadroRequest request,
        CancellationToken cancellationToken)
    {
        var tarefa = await _servico.MoverNoQuadroAsync(ObterUsuarioId(), id, request, cancellationToken);
        if (tarefa is null)
            return NaoEncontrado("Tarefa nao encontrada.");

        return Ok(tarefa);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluida = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluida)
            return NaoEncontrado("Tarefa nao encontrada.");

        return NoContent();
    }
}
