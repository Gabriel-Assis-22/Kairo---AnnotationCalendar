using Kairo.Core.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kairo.Core.Dados.Configuracoes;

public sealed class CompromissoConfiguracao : IEntityTypeConfiguration<Compromisso>
{
    public void Configure(EntityTypeBuilder<Compromisso> builder)
    {
        builder.ToTable("compromissos");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(c => c.EspacoDeTrabalhoId).HasColumnName("espaco_de_trabalho_id").IsRequired();
        builder.Property(c => c.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
        builder.Property(c => c.Descricao).HasColumnName("descricao").HasMaxLength(4000);
        builder.Property(c => c.DataDeInicio).HasColumnName("data_de_inicio").IsRequired();
        builder.Property(c => c.DataDeFim).HasColumnName("data_de_fim").IsRequired();
        builder.Property(c => c.DiaInteiro).HasColumnName("dia_inteiro").IsRequired();
        builder.Property(c => c.Local).HasColumnName("local").HasMaxLength(250);
        builder.Property(c => c.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(c => c.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(c => c.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(c => c.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(c => c.Excluido).HasColumnName("excluido").IsRequired();
        builder.Property(c => c.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(c => new { c.UsuarioId, c.EspacoDeTrabalhoId, c.Excluido, c.DataDeInicio })
            .HasDatabaseName("ix_compromissos_usuario_espaco_inicio");
        builder.HasIndex(c => new { c.UsuarioId, c.SequenciaDeAlteracao })
            .HasDatabaseName("ix_compromissos_usuario_seq");
    }
}

public sealed class AnotacaoConfiguracao : IEntityTypeConfiguration<Anotacao>
{
    public void Configure(EntityTypeBuilder<Anotacao> builder)
    {
        builder.ToTable("anotacoes");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(a => a.EspacoDeTrabalhoId).HasColumnName("espaco_de_trabalho_id").IsRequired();
        builder.Property(a => a.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
        builder.Property(a => a.Conteudo).HasColumnName("conteudo").IsRequired();
        builder.Property(a => a.EhCopiaDeConflito).HasColumnName("eh_copia_de_conflito").IsRequired();
        builder.Property(a => a.AnotacaoOrigemId).HasColumnName("anotacao_origem_id");
        builder.Property(a => a.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(a => a.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(a => a.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(a => a.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(a => a.Excluida).HasColumnName("excluida").IsRequired();
        builder.Property(a => a.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(a => new { a.UsuarioId, a.EspacoDeTrabalhoId, a.Excluida, a.DataDeAtualizacao })
            .HasDatabaseName("ix_anotacoes_usuario_espaco_atualizacao");
        builder.HasIndex(a => new { a.UsuarioId, a.SequenciaDeAlteracao })
            .HasDatabaseName("ix_anotacoes_usuario_seq");
    }
}

public sealed class LembreteConfiguracao : IEntityTypeConfiguration<Lembrete>
{
    public void Configure(EntityTypeBuilder<Lembrete> builder)
    {
        builder.ToTable("lembretes");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id).HasColumnName("id");
        builder.Property(l => l.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(l => l.EspacoDeTrabalhoId).HasColumnName("espaco_de_trabalho_id").IsRequired();
        builder.Property(l => l.TipoAlvo).HasColumnName("tipo_alvo").IsRequired();
        builder.Property(l => l.AlvoId).HasColumnName("alvo_id");
        builder.Property(l => l.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
        builder.Property(l => l.DataHoraDisparo).HasColumnName("data_hora_disparo").IsRequired();
        builder.Property(l => l.Canal).HasColumnName("canal").IsRequired();
        builder.Property(l => l.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(l => l.Disparado).HasColumnName("disparado").IsRequired();
        builder.Property(l => l.DataDeDisparo).HasColumnName("data_de_disparo");
        builder.Property(l => l.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(l => l.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(l => l.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(l => l.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(l => l.Excluido).HasColumnName("excluido").IsRequired();
        builder.Property(l => l.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(l => new { l.UsuarioId, l.Excluido, l.Ativo, l.DataHoraDisparo })
            .HasDatabaseName("ix_lembretes_usuario_ativo_disparo");
        builder.HasIndex(l => new { l.UsuarioId, l.SequenciaDeAlteracao })
            .HasDatabaseName("ix_lembretes_usuario_seq");
    }
}

public sealed class AnexoConfiguracao : IEntityTypeConfiguration<Anexo>
{
    public void Configure(EntityTypeBuilder<Anexo> builder)
    {
        builder.ToTable("anexos");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(a => a.EspacoDeTrabalhoId).HasColumnName("espaco_de_trabalho_id").IsRequired();
        builder.Property(a => a.TipoAlvo).HasColumnName("tipo_alvo").IsRequired();
        builder.Property(a => a.AlvoId).HasColumnName("alvo_id").IsRequired();
        builder.Property(a => a.NomeOriginal).HasColumnName("nome_original").HasMaxLength(255).IsRequired();
        builder.Property(a => a.TipoConteudo).HasColumnName("tipo_conteudo").HasMaxLength(150).IsRequired();
        builder.Property(a => a.TamanhoEmBytes).HasColumnName("tamanho_em_bytes").IsRequired();
        builder.Property(a => a.CaminhoArmazenamento).HasColumnName("caminho_armazenamento").HasMaxLength(500).IsRequired();
        builder.Property(a => a.HashSha256).HasColumnName("hash_sha256").HasMaxLength(64).IsRequired();
        builder.Property(a => a.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(a => a.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(a => a.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(a => a.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(a => a.Excluido).HasColumnName("excluido").IsRequired();
        builder.Property(a => a.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(a => new { a.UsuarioId, a.TipoAlvo, a.AlvoId, a.Excluido })
            .HasDatabaseName("ix_anexos_usuario_alvo");
        builder.HasIndex(a => new { a.UsuarioId, a.SequenciaDeAlteracao })
            .HasDatabaseName("ix_anexos_usuario_seq");
    }
}

public sealed class PreferenciaVisualConfiguracao : IEntityTypeConfiguration<PreferenciaVisual>
{
    public void Configure(EntityTypeBuilder<PreferenciaVisual> builder)
    {
        builder.ToTable("preferencias_visuais");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(p => p.Tema).HasColumnName("tema").IsRequired();
        builder.Property(p => p.EstiloDeSuperficie).HasColumnName("estilo_de_superficie").IsRequired();
        builder.Property(p => p.PaletaId).HasColumnName("paleta_id").HasMaxLength(40).IsRequired();
        builder.Property(p => p.EfeitosReduzidos).HasColumnName("efeitos_reduzidos").IsRequired();
        builder.Property(p => p.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(p => p.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(p => p.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();

        builder.HasIndex(p => p.UsuarioId).IsUnique().HasDatabaseName("ix_preferencias_usuario");
    }
}

public sealed class OperacaoSincronizacaoProcessadaConfiguracao : IEntityTypeConfiguration<OperacaoSincronizacaoProcessada>
{
    public void Configure(EntityTypeBuilder<OperacaoSincronizacaoProcessada> builder)
    {
        builder.ToTable("operacoes_sincronizacao_processadas");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(o => o.IdOperacao).HasColumnName("id_operacao").IsRequired();
        builder.Property(o => o.DispositivoId).HasColumnName("dispositivo_id").HasMaxLength(120).IsRequired();
        builder.Property(o => o.TipoEntidade).HasColumnName("tipo_entidade").IsRequired();
        builder.Property(o => o.EntidadeId).HasColumnName("entidade_id").IsRequired();
        builder.Property(o => o.Estado).HasColumnName("estado").IsRequired();
        builder.Property(o => o.ResultadoJson).HasColumnName("resultado_json").IsRequired();
        builder.Property(o => o.ProcessadaEm).HasColumnName("processada_em").IsRequired();

        builder.HasIndex(o => new { o.UsuarioId, o.IdOperacao })
            .IsUnique()
            .HasDatabaseName("ix_ops_sync_usuario_operacao");
    }
}
