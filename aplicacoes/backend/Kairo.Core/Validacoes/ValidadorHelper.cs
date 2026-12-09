using FluentValidation;
using Kairo.Core.Comum.Excecoes;

namespace Kairo.Core.Validacoes;

public static class ValidadorHelper
{
    public static async Task ValidarAsync<T>(
        IValidator<T> validador,
        T modelo,
        CancellationToken cancellationToken)
    {
        var resultado = await validador.ValidateAsync(modelo, cancellationToken);
        if (resultado.IsValid)
            return;

        var erros = resultado.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        throw new ExcecaoDeValidacao("Os dados informados sao invalidos.", erros);
    }
}
