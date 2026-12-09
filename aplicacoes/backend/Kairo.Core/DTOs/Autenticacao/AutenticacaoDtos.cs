namespace Kairo.Core.DTOs.Autenticacao;

public sealed record RegistrarUsuarioRequest(
    string Nome,
    string Email,
    string Senha,
    string? FusoHorario,
    string? DispositivoId);

public sealed record LoginRequest(
    string Email,
    string Senha,
    string? DispositivoId);

public sealed record RenovarTokenRequest(
    string? RefreshToken,
    string? DispositivoId);

public sealed record LogoutRequest(
    string? RefreshToken);

public sealed record SolicitarRecuperacaoSenhaRequest(
    string Email);

public sealed record RedefinirSenhaRequest(
    string Email,
    string Token,
    string NovaSenha);

public sealed record AtualizarPerfilRequest(
    string Nome,
    string? FusoHorario);

public sealed record UsuarioResumoResponse(
    Guid Id,
    string Nome,
    string Email,
    string FusoHorario,
    bool EmailConfirmado);

public sealed record AutenticacaoResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiraEm,
    string? RefreshToken,
    DateTimeOffset RefreshTokenExpiraEm,
    UsuarioResumoResponse Usuario);
