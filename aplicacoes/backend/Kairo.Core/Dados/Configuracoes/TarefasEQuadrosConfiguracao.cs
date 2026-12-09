using Kairo.Core.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kairo.Core.Dados.Configuracoes;

public sealed class QuadroConfiguracao : IEntityTypeConfiguration<Quadro>
{
    public void Configure(EntityTypeBuilder<Quadro> builder)
    {
        builder.ToTable("quadros");
        builder.HasKey(q => q.Id);

        builder.Property(q => q.Id).HasColumnName("id");
        builder.Property(q => q.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(q => q.EspacoDeTrabalhoId).HasColumnName("espaco_de_trabalho_id").IsRequired();
        builder.Property(q => q.Nome).HasColumnName("nome").HasMaxLength(120).IsRequired();
        builder.Property(q => q.Descricao).HasColumnName("descricao").HasMaxLength(400);
        builder.Property(q => q.EhPadrao).HasColumnName("eh_padrao").IsRequired();
        builder.Property(q => q.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(q => q.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(q => q.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(q => q.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(q => q.Excluido).HasColumnName("excluido").IsRequired();
        builder.Property(q => q.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(q => new { q.UsuarioId, q.EspacoDeTrabalhoId, q.Excluido })
            .HasDatabaseName("ix_quadros_usuario_espaco_excluido");
        builder.HasIndex(q => new { q.UsuarioId, q.SequenciaDeAlteracao })
            .HasDatabaseName("ix_quadros_usuario_seq");

        builder.HasMany(q => q.Colunas)
            .WithOne()
            .HasForeignKey(c => c.QuadroId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ColunaConfiguracao : IEntityTypeConfiguration<Coluna>
{
    public void Configure(EntityTypeBuilder<Coluna> builder)
    {
        builder.ToTable("colunas");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(c => c.QuadroId).HasColumnName("quadro_id").IsRequired();
        builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(80).IsRequired();
        builder.Property(c => c.Posicao).HasColumnName("posicao").IsRequired();
        builder.Property(c => c.EhColunaDeConclusao).HasColumnName("eh_coluna_de_conclusao").IsRequired();
        builder.Property(c => c.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(c => c.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(c => c.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(c => c.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(c => c.Excluida).HasColumnName("excluida").IsRequired();
        builder.Property(c => c.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(c => new { c.QuadroId, c.Excluida, c.Posicao })
            .HasDatabaseName("ix_colunas_quadro_excluida_posicao");
        builder.HasIndex(c => new { c.UsuarioId, c.SequenciaDeAlteracao })
            .HasDatabaseName("ix_colunas_usuario_seq");
    }
}

public sealed class EtiquetaConfiguracao : IEntityTypeConfiguration<Etiqueta>
{
    public void Configure(EntityTypeBuilder<Etiqueta> builder)
    {
        builder.ToTable("etiquetas");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(e => e.EspacoDeTrabalhoId).HasColumnName("espaco_de_trabalho_id").IsRequired();
        builder.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(60).IsRequired();
        builder.Property(e => e.Cor).HasColumnName("cor").HasMaxLength(20).IsRequired();
        builder.Property(e => e.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(e => e.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(e => e.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(e => e.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(e => e.Excluida).HasColumnName("excluida").IsRequired();
        builder.Property(e => e.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(e => new { e.UsuarioId, e.EspacoDeTrabalhoId, e.Excluida })
            .HasDatabaseName("ix_etiquetas_usuario_espaco_excluida");
        builder.HasIndex(e => new { e.UsuarioId, e.SequenciaDeAlteracao })
            .HasDatabaseName("ix_etiquetas_usuario_seq");
    }
}

public sealed class TarefaConfiguracao : IEntityTypeConfiguration<Tarefa>
{
    public void Configure(EntityTypeBuilder<Tarefa> builder)
    {
        builder.ToTable("tarefas");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(t => t.EspacoDeTrabalhoId).HasColumnName("espaco_de_trabalho_id").IsRequired();
        builder.Property(t => t.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
        builder.Property(t => t.Descricao).HasColumnName("descricao").HasMaxLength(4000);
        builder.Property(t => t.DataDeInicio).HasColumnName("data_de_inicio");
        builder.Property(t => t.DataDePrazo).HasColumnName("data_de_prazo");
        builder.Property(t => t.PrazoTemHorario).HasColumnName("prazo_tem_horario").IsRequired();
        builder.Property(t => t.Prioridade).HasColumnName("prioridade").IsRequired();
        builder.Property(t => t.Situacao).HasColumnName("situacao").IsRequired();
        builder.Property(t => t.DataDeConclusao).HasColumnName("data_de_conclusao");
        builder.Property(t => t.QuadroId).HasColumnName("quadro_id");
        builder.Property(t => t.ColunaId).HasColumnName("coluna_id");
        builder.Property(t => t.Posicao).HasColumnName("posicao").IsRequired();
        builder.Property(t => t.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(t => t.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(t => t.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(t => t.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(t => t.Excluida).HasColumnName("excluida").IsRequired();
        builder.Property(t => t.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(t => new { t.UsuarioId, t.EspacoDeTrabalhoId, t.Excluida, t.DataDePrazo })
            .HasDatabaseName("ix_tarefas_usuario_espaco_excluida_prazo");
        builder.HasIndex(t => new { t.UsuarioId, t.QuadroId, t.ColunaId, t.Posicao })
            .HasDatabaseName("ix_tarefas_kanban");
        builder.HasIndex(t => new { t.UsuarioId, t.SequenciaDeAlteracao })
            .HasDatabaseName("ix_tarefas_usuario_seq");

        builder.HasMany(t => t.TarefaEtiquetas)
            .WithOne()
            .HasForeignKey(te => te.TarefaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class TarefaEtiquetaConfiguracao : IEntityTypeConfiguration<TarefaEtiqueta>
{
    public void Configure(EntityTypeBuilder<TarefaEtiqueta> builder)
    {
        builder.ToTable("tarefa_etiquetas");
        builder.HasKey(te => new { te.TarefaId, te.EtiquetaId });

        builder.Property(te => te.TarefaId).HasColumnName("tarefa_id");
        builder.Property(te => te.EtiquetaId).HasColumnName("etiqueta_id");

        builder.HasOne(te => te.Etiqueta)
            .WithMany()
            .HasForeignKey(te => te.EtiquetaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
