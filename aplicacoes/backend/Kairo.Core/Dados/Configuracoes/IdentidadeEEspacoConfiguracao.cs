using Kairo.Core.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kairo.Core.Dados.Configuracoes;

public sealed class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");
        builder.Property(u => u.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
        builder.Property(u => u.FusoHorario).HasColumnName("fuso_horario").HasMaxLength(80).IsRequired();
        builder.Property(u => u.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(u => u.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
    }
}

public sealed class TokenDeAtualizacaoConfiguracao : IEntityTypeConfiguration<TokenDeAtualizacao>
{
    public void Configure(EntityTypeBuilder<TokenDeAtualizacao> builder)
    {
        builder.ToTable("tokens_de_atualizacao");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(t => t.FamiliaId).HasColumnName("familia_id").IsRequired();
        builder.Property(t => t.DispositivoId).HasColumnName("dispositivo_id").HasMaxLength(120).IsRequired();
        builder.Property(t => t.HashToken).HasColumnName("hash_token").HasMaxLength(128).IsRequired();
        builder.Property(t => t.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(t => t.ExpiraEm).HasColumnName("expira_em").IsRequired();
        builder.Property(t => t.RevogadoEm).HasColumnName("revogado_em");
        builder.Property(t => t.SubstituidoPorHash).HasColumnName("substituido_por_hash").HasMaxLength(128);

        builder.HasIndex(t => t.HashToken).IsUnique().HasDatabaseName("ix_tokens_hash");
        builder.HasIndex(t => new { t.UsuarioId, t.FamiliaId }).HasDatabaseName("ix_tokens_usuario_familia");

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(t => t.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class EspacoDeTrabalhoConfiguracao : IEntityTypeConfiguration<EspacoDeTrabalho>
{
    public void Configure(EntityTypeBuilder<EspacoDeTrabalho> builder)
    {
        builder.ToTable("espacos_de_trabalho");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        builder.Property(e => e.Descricao).HasColumnName("descricao").HasMaxLength(400);
        builder.Property(e => e.Cor).HasColumnName("cor").HasMaxLength(20).IsRequired();
        builder.Property(e => e.Icone).HasColumnName("icone").HasMaxLength(50).IsRequired();
        builder.Property(e => e.EhPadrao).HasColumnName("eh_padrao").IsRequired();
        builder.Property(e => e.DataDeCriacao).HasColumnName("data_de_criacao").IsRequired();
        builder.Property(e => e.DataDeAtualizacao).HasColumnName("data_de_atualizacao").IsRequired();
        builder.Property(e => e.Versao).HasColumnName("versao").IsConcurrencyToken().IsRequired();
        builder.Property(e => e.SequenciaDeAlteracao).HasColumnName("sequencia_de_alteracao").IsRequired();
        builder.Property(e => e.Excluido).HasColumnName("excluido").IsRequired();
        builder.Property(e => e.DataDeExclusao).HasColumnName("data_de_exclusao");

        builder.HasIndex(e => new { e.UsuarioId, e.Excluido }).HasDatabaseName("ix_espacos_usuario_excluido");
        builder.HasIndex(e => new { e.UsuarioId, e.SequenciaDeAlteracao }).HasDatabaseName("ix_espacos_usuario_seq");

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
