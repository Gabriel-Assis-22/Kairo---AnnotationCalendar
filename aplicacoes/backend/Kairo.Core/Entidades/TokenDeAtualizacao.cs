namespace Kairo.Core.Entidades;

public sealed class TokenDeAtualizacao
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid FamiliaId { get; private set; }
    public string DispositivoId { get; private set; } = string.Empty;
    public string HashToken { get; private set; } = string.Empty;
    public DateTimeOffset CriadoEm { get; private set; }
    public DateTimeOffset ExpiraEm { get; private set; }
    public DateTimeOffset? RevogadoEm { get; private set; }
    public string? SubstituidoPorHash { get; private set; }

    private TokenDeAtualizacao()
    {
    }

    public TokenDeAtualizacao(
        Guid usuarioId,
        Guid familiaId,
        string dispositivoId,
        string hashToken,
        DateTimeOffset criadoEm,
        DateTimeOffset expiraEm)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        FamiliaId = familiaId;
        DispositivoId = string.IsNullOrWhiteSpace(dispositivoId) ? "desconhecido" : dispositivoId.Trim();
        HashToken = hashToken;
        CriadoEm = criadoEm;
        ExpiraEm = expiraEm;
    }

    public bool EstaAtivo(DateTimeOffset agora) => RevogadoEm is null && ExpiraEm > agora;

    public bool FoiSubstituido => !string.IsNullOrEmpty(SubstituidoPorHash);

    public void Revogar(DateTimeOffset agora, string? substituidoPorHash = null)
    {
        if (RevogadoEm is not null)
            return;

        RevogadoEm = agora;
        SubstituidoPorHash = substituidoPorHash;
    }
}
