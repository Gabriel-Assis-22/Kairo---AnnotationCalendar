using Kairo.Core.Comum.Constantes;
using Kairo.Core.DTOs.Anexos;
using Kairo.Core.Enumeradores;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/anexos")]
public sealed class AnexosController : KairoControllerBase
{
    private readonly IServicoDeAnexos _servico;

    public AnexosController(IServicoDeAnexos servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AnexoResponse>>> ObterPorAlvoAsync(
        [FromQuery] TipoAlvoAnexo tipoAlvo,
        [FromQuery] Guid alvoId,
        CancellationToken cancellationToken)
    {
        var anexos = await _servico.ObterPorAlvoAsync(ObterUsuarioId(), tipoAlvo, alvoId, cancellationToken);
        return Ok(anexos);
    }

    [HttpPost]
    [RequestSizeLimit(KairoConstantes.TamanhoMaximoAnexoBytes + 1024 * 1024)]
    public async Task<ActionResult<AnexoResponse>> EnviarAsync(
        [FromForm] Guid? id,
        [FromForm] Guid espacoDeTrabalhoId,
        [FromForm] TipoAlvoAnexo tipoAlvo,
        [FromForm] Guid alvoId,
        IFormFile arquivo,
        CancellationToken cancellationToken)
    {
        if (arquivo is null || arquivo.Length == 0)
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Arquivo ausente.",
                Detail = "Envie um arquivo valido para o anexo."
            });

        var metadados = new CriarAnexoMetadadosRequest(
            id,
            espacoDeTrabalhoId,
            tipoAlvo,
            alvoId,
            arquivo.FileName,
            arquivo.ContentType,
            arquivo.Length);

        await using var fluxo = arquivo.OpenReadStream();
        var anexo = await _servico.EnviarAsync(ObterUsuarioId(), metadados, fluxo, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, anexo);
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> BaixarAsync(Guid id, CancellationToken cancellationToken)
    {
        var resultado = await _servico.BaixarAsync(ObterUsuarioId(), id, cancellationToken);
        if (resultado is null)
            return NaoEncontrado("Anexo nao encontrado.");

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(resultado.Conteudo, resultado.TipoConteudo, resultado.NomeOriginal);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var excluido = await _servico.ExcluirAsync(ObterUsuarioId(), id, cancellationToken);
        if (!excluido)
            return NaoEncontrado("Anexo nao encontrado.");

        return NoContent();
    }
}
