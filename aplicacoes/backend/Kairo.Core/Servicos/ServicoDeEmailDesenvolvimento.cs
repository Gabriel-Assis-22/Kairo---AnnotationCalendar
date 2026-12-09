using Kairo.Core.Interfaces.Servicos;
using Microsoft.Extensions.Logging;

namespace Kairo.Core.Servicos;

// Implementacao neutra e segura para o MVP enquanto um provedor SMTP/transacional nao for acoplado.
// Nunca registra o token completo nos logs para preservar a seguranca.
public sealed class ServicoDeEmailDesenvolvimento : IServicoDeEmail
{
    private readonly ILogger<ServicoDeEmailDesenvolvimento> _logger;

    public ServicoDeEmailDesenvolvimento(ILogger<ServicoDeEmailDesenvolvimento> logger)
    {
        _logger = logger;
    }

    public Task EnviarRecuperacaoDeSenhaAsync(
        string emailDestino,
        string nomeUsuario,
        string tokenRecuperacao,
        CancellationToken cancellationToken)
    {
        var dominio = emailDestino.Contains('@') ? emailDestino.Split('@')[1] : "desconhecido";
        _logger.LogInformation(
            "Solicitacao de envio de recuperacao de senha preparada para dominio {Dominio}. Provedor SMTP ainda nao configurado; token omitido por seguranca.",
            dominio);

        return Task.CompletedTask;
    }
}
