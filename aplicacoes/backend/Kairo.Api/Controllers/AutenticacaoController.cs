using Kairo.Core.DTOs.Autenticacao;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Kairo.Api.Controllers;

[ApiController]
[Route("api/v1/autenticacao")]
public sealed class AutenticacaoController : KairoControllerBase
{
    private const string NomeCookieRefresh = "kairo_refresh_token";
    private const string CabecalhoPlataforma = "X-Kairo-Plataforma";

    private readonly IServicoDeAutenticacao _servico;
    private readonly IConfiguration _configuracao;
    private readonly IWebHostEnvironment _ambiente;

    public AutenticacaoController(
        IServicoDeAutenticacao servico,
        IConfiguration configuracao,
        IWebHostEnvironment ambiente)
    {
        _servico = servico;
        _configuracao = configuracao;
        _ambiente = ambiente;
    }

    [HttpPost("registrar")]
    [AllowAnonymous]
    [EnableRateLimiting("autenticacao")]
    public async Task<ActionResult<AutenticacaoResponse>> RegistrarAsync(
        [FromBody] RegistrarUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        var ehClienteNativo = EhClienteAndroid();
        var resposta = await _servico.RegistrarAsync(request, retornarRefreshNoCorpo: true, cancellationToken);

        return PrepararRespostaDeSessao(resposta, ehClienteNativo);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("autenticacao")]
    public async Task<ActionResult<AutenticacaoResponse>> LoginAsync(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var ehClienteNativo = EhClienteAndroid();
        var resposta = await _servico.LoginAsync(request, retornarRefreshNoCorpo: true, cancellationToken);

        return PrepararRespostaDeSessao(resposta, ehClienteNativo);
    }

    [HttpPost("renovar")]
    [AllowAnonymous]
    [EnableRateLimiting("autenticacao")]
    public async Task<ActionResult<AutenticacaoResponse>> RenovarAsync(
        [FromBody] RenovarTokenRequest? request,
        CancellationToken cancellationToken)
    {
        var ehClienteNativo = EhClienteAndroid();
        var tokenRecebido = ehClienteNativo
            ? request?.RefreshToken
            : Request.Cookies[NomeCookieRefresh] ?? request?.RefreshToken;

        var resposta = await _servico.RenovarTokenAsync(
            tokenRecebido ?? string.Empty,
            request?.DispositivoId,
            retornarRefreshNoCorpo: true,
            cancellationToken);

        return PrepararRespostaDeSessao(resposta, ehClienteNativo);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> LogoutAsync(
        [FromBody] LogoutRequest? request,
        CancellationToken cancellationToken)
    {
        var token = Request.Cookies[NomeCookieRefresh] ?? request?.RefreshToken;
        await _servico.LogoutAsync(ObterUsuarioId(), token, cancellationToken);
        RemoverCookieRefresh();

        return NoContent();
    }

    [HttpPost("recuperar-senha")]
    [AllowAnonymous]
    [EnableRateLimiting("autenticacao")]
    public async Task<IActionResult> SolicitarRecuperacaoDeSenhaAsync(
        [FromBody] SolicitarRecuperacaoSenhaRequest request,
        CancellationToken cancellationToken)
    {
        await _servico.SolicitarRecuperacaoDeSenhaAsync(request, cancellationToken);

        return Ok(new
        {
            mensagem = "Se o e-mail informado estiver cadastrado, voce recebera instrucoes para redefinir sua senha."
        });
    }

    [HttpPost("redefinir-senha")]
    [AllowAnonymous]
    [EnableRateLimiting("autenticacao")]
    public async Task<IActionResult> RedefinirSenhaAsync(
        [FromBody] RedefinirSenhaRequest request,
        CancellationToken cancellationToken)
    {
        await _servico.RedefinirSenhaAsync(request, cancellationToken);
        return Ok(new { mensagem = "Senha redefinida com sucesso." });
    }

    [HttpGet("perfil")]
    [Authorize]
    public async Task<ActionResult<UsuarioResumoResponse>> ObterPerfilAsync(CancellationToken cancellationToken)
    {
        var perfil = await _servico.ObterPerfilAsync(ObterUsuarioId(), cancellationToken);
        if (perfil is null)
            return NaoEncontrado("Usuario nao encontrado.");

        return Ok(perfil);
    }

    [HttpPut("perfil")]
    [Authorize]
    public async Task<ActionResult<UsuarioResumoResponse>> AtualizarPerfilAsync(
        [FromBody] AtualizarPerfilRequest request,
        CancellationToken cancellationToken)
    {
        var perfil = await _servico.AtualizarPerfilAsync(ObterUsuarioId(), request, cancellationToken);
        return Ok(perfil);
    }

    private bool EhClienteAndroid()
    {
        var valor = Request.Headers[CabecalhoPlataforma].FirstOrDefault();
        return string.Equals(valor, "android", StringComparison.OrdinalIgnoreCase);
    }

    private ActionResult<AutenticacaoResponse> PrepararRespostaDeSessao(
        AutenticacaoResponse resposta,
        bool ehClienteNativo)
    {
        if (ehClienteNativo)
            return Ok(resposta);

        if (!string.IsNullOrWhiteSpace(resposta.RefreshToken))
            DefinirCookieRefresh(resposta.RefreshToken, resposta.RefreshTokenExpiraEm);

        // Na Web o refresh token permanece apenas no cookie HttpOnly, nunca exposto ao JavaScript.
        return Ok(resposta with { RefreshToken = null });
    }

    private void DefinirCookieRefresh(string refreshToken, DateTimeOffset expiraEm)
    {
        var crossSite = _configuracao.GetValue<bool>("Cookies:SameSiteCrossSite");
        Response.Cookies.Append(NomeCookieRefresh, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = !_ambiente.IsDevelopment() || crossSite,
            SameSite = crossSite ? SameSiteMode.None : SameSiteMode.Lax,
            Expires = expiraEm,
            Path = "/api/v1/autenticacao"
        });
    }

    private void RemoverCookieRefresh()
    {
        var crossSite = _configuracao.GetValue<bool>("Cookies:SameSiteCrossSite");
        Response.Cookies.Delete(NomeCookieRefresh, new CookieOptions
        {
            HttpOnly = true,
            Secure = !_ambiente.IsDevelopment() || crossSite,
            SameSite = crossSite ? SameSiteMode.None : SameSiteMode.Lax,
            Path = "/api/v1/autenticacao"
        });
    }
}
