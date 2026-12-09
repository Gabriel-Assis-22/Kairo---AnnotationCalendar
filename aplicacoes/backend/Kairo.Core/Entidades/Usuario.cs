using Kairo.Core.Comum.Excecoes;
using Microsoft.AspNetCore.Identity;

namespace Kairo.Core.Entidades;

public sealed class Usuario : IdentityUser<Guid>
{
    public string Nome { get; private set; } = string.Empty;
    public string FusoHorario { get; private set; } = "America/Sao_Paulo";
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }

    private Usuario()
    {
    }

    public Usuario(string nome, string email, string? fusoHorario, DateTimeOffset agora)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome do usuario e obrigatorio.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ExcecaoDeDominio("O e-mail do usuario e obrigatorio.");

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        UserName = Email;
        FusoHorario = string.IsNullOrWhiteSpace(fusoHorario) ? "America/Sao_Paulo" : fusoHorario.Trim();
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
    }

    public void AtualizarPerfil(string nome, string? fusoHorario, DateTimeOffset agora)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome do usuario e obrigatorio.");

        Nome = nome.Trim();
        if (!string.IsNullOrWhiteSpace(fusoHorario))
            FusoHorario = fusoHorario.Trim();

        DataDeAtualizacao = agora;
    }
}
