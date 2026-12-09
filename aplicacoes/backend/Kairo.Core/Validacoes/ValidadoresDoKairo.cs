using FluentValidation;
using Kairo.Core.Comum.Constantes;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.DTOs.Autenticacao;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.DTOs.EspacosDeTrabalho;
using Kairo.Core.DTOs.Etiquetas;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.DTOs.Preferencias;
using Kairo.Core.DTOs.Quadros;
using Kairo.Core.DTOs.Sincronizacao;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.Validacoes;

public sealed class RegistrarUsuarioValidator : AbstractValidator<RegistrarUsuarioRequest>
{
    public RegistrarUsuarioValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Senha).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.FusoHorario).MaximumLength(80);
    }
}

public sealed class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Senha).NotEmpty();
    }
}

public sealed class SolicitarRecuperacaoSenhaValidator : AbstractValidator<SolicitarRecuperacaoSenhaRequest>
{
    public SolicitarRecuperacaoSenhaValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

public sealed class RedefinirSenhaValidator : AbstractValidator<RedefinirSenhaRequest>
{
    public RedefinirSenhaValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.NovaSenha).NotEmpty().MinimumLength(8).MaximumLength(128);
    }
}

public sealed class CriarEspacoDeTrabalhoValidator : AbstractValidator<CriarEspacoDeTrabalhoRequest>
{
    public CriarEspacoDeTrabalhoValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Descricao).MaximumLength(400);
        RuleFor(x => x.Cor).MaximumLength(20);
        RuleFor(x => x.Icone).MaximumLength(50);
    }
}

public sealed class AtualizarEspacoDeTrabalhoValidator : AbstractValidator<AtualizarEspacoDeTrabalhoRequest>
{
    public AtualizarEspacoDeTrabalhoValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Descricao).MaximumLength(400);
        RuleFor(x => x.Cor).MaximumLength(20);
        RuleFor(x => x.Icone).MaximumLength(50);
    }
}

public sealed class CriarTarefaValidator : AbstractValidator<CriarTarefaRequest>
{
    public CriarTarefaValidator()
    {
        RuleFor(x => x.EspacoDeTrabalhoId).NotEmpty();
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Descricao).MaximumLength(4000);
        RuleFor(x => x.Prioridade).IsInEnum();
        RuleFor(x => x.Posicao).GreaterThanOrEqualTo(0);
        RuleFor(x => x)
            .Must(x => !x.DataDeInicio.HasValue || !x.DataDePrazo.HasValue || x.DataDePrazo >= x.DataDeInicio)
            .WithMessage("A data de prazo nao pode ser anterior a data de inicio.");
    }
}

public sealed class AtualizarTarefaValidator : AbstractValidator<AtualizarTarefaRequest>
{
    public AtualizarTarefaValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Descricao).MaximumLength(4000);
        RuleFor(x => x.Prioridade).IsInEnum();
        RuleFor(x => x.Situacao).IsInEnum();
        RuleFor(x => x.Posicao).GreaterThanOrEqualTo(0);
        RuleFor(x => x)
            .Must(x => !x.DataDeInicio.HasValue || !x.DataDePrazo.HasValue || x.DataDePrazo >= x.DataDeInicio)
            .WithMessage("A data de prazo nao pode ser anterior a data de inicio.");
    }
}

public sealed class CriarEtiquetaValidator : AbstractValidator<CriarEtiquetaRequest>
{
    public CriarEtiquetaValidator()
    {
        RuleFor(x => x.EspacoDeTrabalhoId).NotEmpty();
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Cor).MaximumLength(20);
    }
}

public sealed class AtualizarEtiquetaValidator : AbstractValidator<AtualizarEtiquetaRequest>
{
    public AtualizarEtiquetaValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Cor).MaximumLength(20);
    }
}

public sealed class CriarQuadroValidator : AbstractValidator<CriarQuadroRequest>
{
    public CriarQuadroValidator()
    {
        RuleFor(x => x.EspacoDeTrabalhoId).NotEmpty();
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Descricao).MaximumLength(400);
    }
}

public sealed class AtualizarQuadroValidator : AbstractValidator<AtualizarQuadroRequest>
{
    public AtualizarQuadroValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Descricao).MaximumLength(400);
    }
}

public sealed class CriarColunaValidator : AbstractValidator<CriarColunaRequest>
{
    public CriarColunaValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Posicao).GreaterThanOrEqualTo(0);
    }
}

public sealed class AtualizarColunaValidator : AbstractValidator<AtualizarColunaRequest>
{
    public AtualizarColunaValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Posicao).GreaterThanOrEqualTo(0);
    }
}

public sealed class CriarCompromissoValidator : AbstractValidator<CriarCompromissoRequest>
{
    public CriarCompromissoValidator()
    {
        RuleFor(x => x.EspacoDeTrabalhoId).NotEmpty();
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Descricao).MaximumLength(4000);
        RuleFor(x => x.Local).MaximumLength(250);
        RuleFor(x => x)
            .Must(x => x.DataDeFim >= x.DataDeInicio)
            .WithMessage("A data de termino nao pode ser anterior a data de inicio.");
    }
}

public sealed class AtualizarCompromissoValidator : AbstractValidator<AtualizarCompromissoRequest>
{
    public AtualizarCompromissoValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Descricao).MaximumLength(4000);
        RuleFor(x => x.Local).MaximumLength(250);
        RuleFor(x => x)
            .Must(x => x.DataDeFim >= x.DataDeInicio)
            .WithMessage("A data de termino nao pode ser anterior a data de inicio.");
    }
}

public sealed class CriarAnotacaoValidator : AbstractValidator<CriarAnotacaoRequest>
{
    public CriarAnotacaoValidator()
    {
        RuleFor(x => x.EspacoDeTrabalhoId).NotEmpty();
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Conteudo).MaximumLength(100000);
    }
}

public sealed class AtualizarAnotacaoValidator : AbstractValidator<AtualizarAnotacaoRequest>
{
    public AtualizarAnotacaoValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Conteudo).MaximumLength(100000);
    }
}

public sealed class CriarLembreteValidator : AbstractValidator<CriarLembreteRequest>
{
    public CriarLembreteValidator()
    {
        RuleFor(x => x.EspacoDeTrabalhoId).NotEmpty();
        RuleFor(x => x.TipoAlvo).IsInEnum();
        RuleFor(x => x.Canal).IsInEnum();
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x)
            .Must(x => x.TipoAlvo == TipoAlvoLembrete.Avulso || x.AlvoId.HasValue)
            .WithMessage("Informe o registro alvo para lembretes vinculados.");
    }
}

public sealed class AtualizarLembreteValidator : AbstractValidator<AtualizarLembreteRequest>
{
    public AtualizarLembreteValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Canal).IsInEnum();
    }
}

public sealed class AtualizarPreferenciaVisualValidator : AbstractValidator<AtualizarPreferenciaVisualRequest>
{
    public AtualizarPreferenciaVisualValidator()
    {
        RuleFor(x => x.Tema).IsInEnum();
        RuleFor(x => x.EstiloDeSuperficie).IsInEnum();
        RuleFor(x => x.PaletaId)
            .NotEmpty()
            .Must(paleta => KairoConstantes.PaletasPermitidas.Contains(paleta))
            .WithMessage("A paleta visual informada nao e valida.");
    }
}

public sealed class PushSincronizacaoValidator : AbstractValidator<PushSincronizacaoRequest>
{
    public PushSincronizacaoValidator()
    {
        RuleFor(x => x.DispositivoId).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Operacoes)
            .NotNull()
            .Must(ops => ops.Count <= KairoConstantes.LimiteOperacoesPush)
            .WithMessage($"O lote de sincronizacao pode conter no maximo {KairoConstantes.LimiteOperacoesPush} operacoes.");

        RuleForEach(x => x.Operacoes).ChildRules(op =>
        {
            op.RuleFor(o => o.IdOperacao).NotEmpty();
            op.RuleFor(o => o.EntidadeId).NotEmpty();
            op.RuleFor(o => o.TipoEntidade).IsInEnum();
            op.RuleFor(o => o.TipoOperacao).IsInEnum();
        });
    }
}
