using System.Security.Claims;
using Kairo.Core.Comum.Excecoes;
using Microsoft.AspNetCore.Mvc;

namespace Kairo.Api.Controllers;

public abstract class KairoControllerBase : ControllerBase
{
    protected Guid ObterUsuarioId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(claim) || !Guid.TryParse(claim, out var usuarioId))
            throw new ExcecaoNaoAutorizado("Usuario autenticado invalido.");

        return usuarioId;
    }

    protected NotFoundObjectResult NaoEncontrado(string detalhe)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Recurso nao encontrado.",
            Detail = detalhe,
            Instance = HttpContext.Request.Path
        };
        problem.Extensions["correlationId"] = HttpContext.TraceIdentifier;
        return NotFound(problem);
    }
}
