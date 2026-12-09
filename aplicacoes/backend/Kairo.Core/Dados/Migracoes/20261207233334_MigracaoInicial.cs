using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Kairo.Core.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class MigracaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "kairo_sequencia_alteracao");

            migrationBuilder.CreateTable(
                name: "anexos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    espaco_de_trabalho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_alvo = table.Column<int>(type: "integer", nullable: false),
                    alvo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome_original = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    tipo_conteudo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    tamanho_em_bytes = table.Column<long>(type: "bigint", nullable: false),
                    caminho_armazenamento = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    hash_sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluido = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anexos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "anotacoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    espaco_de_trabalho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    conteudo = table.Column<string>(type: "text", nullable: false),
                    eh_copia_de_conflito = table.Column<bool>(type: "boolean", nullable: false),
                    anotacao_origem_id = table.Column<Guid>(type: "uuid", nullable: true),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluida = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anotacoes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "compromissos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    espaco_de_trabalho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    descricao = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    data_de_inicio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_fim = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dia_inteiro = table.Column<bool>(type: "boolean", nullable: false),
                    local = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluido = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compromissos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "etiquetas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    espaco_de_trabalho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    cor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluida = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_etiquetas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lembretes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    espaco_de_trabalho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_alvo = table.Column<int>(type: "integer", nullable: false),
                    alvo_id = table.Column<Guid>(type: "uuid", nullable: true),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    data_hora_disparo = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    canal = table.Column<int>(type: "integer", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    disparado = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_disparo = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluido = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lembretes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "operacoes_sincronizacao_processadas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    id_operacao = table.Column<Guid>(type: "uuid", nullable: false),
                    dispositivo_id = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    tipo_entidade = table.Column<int>(type: "integer", nullable: false),
                    entidade_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    resultado_json = table.Column<string>(type: "text", nullable: false),
                    processada_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operacoes_sincronizacao_processadas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "preferencias_visuais",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tema = table.Column<int>(type: "integer", nullable: false),
                    estilo_de_superficie = table.Column<int>(type: "integer", nullable: false),
                    paleta_id = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    efeitos_reduzidos = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_preferencias_visuais", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "quadros",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    espaco_de_trabalho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    descricao = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    eh_padrao = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluido = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quadros", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tarefas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    espaco_de_trabalho_id = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    descricao = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    data_de_inicio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    data_de_prazo = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    prazo_tem_horario = table.Column<bool>(type: "boolean", nullable: false),
                    prioridade = table.Column<int>(type: "integer", nullable: false),
                    situacao = table.Column<int>(type: "integer", nullable: false),
                    data_de_conclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    quadro_id = table.Column<Guid>(type: "uuid", nullable: true),
                    coluna_id = table.Column<Guid>(type: "uuid", nullable: true),
                    posicao = table.Column<int>(type: "integer", nullable: false),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluida = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarefas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    fuso_horario = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "colunas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quadro_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    posicao = table.Column<int>(type: "integer", nullable: false),
                    eh_coluna_de_conclusao = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluida = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_colunas", x => x.id);
                    table.ForeignKey(
                        name: "FK_colunas_quadros_quadro_id",
                        column: x => x.quadro_id,
                        principalTable: "quadros",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tarefa_etiquetas",
                columns: table => new
                {
                    tarefa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    etiqueta_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarefa_etiquetas", x => new { x.tarefa_id, x.etiqueta_id });
                    table.ForeignKey(
                        name: "FK_tarefa_etiquetas_etiquetas_etiqueta_id",
                        column: x => x.etiqueta_id,
                        principalTable: "etiquetas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tarefa_etiquetas_tarefas_tarefa_id",
                        column: x => x.tarefa_id,
                        principalTable: "tarefas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "espacos_de_trabalho",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descricao = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    cor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    icone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    eh_padrao = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_criacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    data_de_atualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    sequencia_de_alteracao = table.Column<long>(type: "bigint", nullable: false),
                    excluido = table.Column<bool>(type: "boolean", nullable: false),
                    data_de_exclusao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_espacos_de_trabalho", x => x.id);
                    table.ForeignKey(
                        name: "FK_espacos_de_trabalho_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tokens_de_atualizacao",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    familia_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dispositivo_id = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    hash_token = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    criado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expira_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revogado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    substituido_por_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tokens_de_atualizacao", x => x.id);
                    table.ForeignKey(
                        name: "FK_tokens_de_atualizacao_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_anexos_usuario_alvo",
                table: "anexos",
                columns: new[] { "usuario_id", "tipo_alvo", "alvo_id", "excluido" });

            migrationBuilder.CreateIndex(
                name: "ix_anexos_usuario_seq",
                table: "anexos",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "ix_anotacoes_usuario_espaco_atualizacao",
                table: "anotacoes",
                columns: new[] { "usuario_id", "espaco_de_trabalho_id", "excluida", "data_de_atualizacao" });

            migrationBuilder.CreateIndex(
                name: "ix_anotacoes_usuario_seq",
                table: "anotacoes",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "ix_colunas_quadro_excluida_posicao",
                table: "colunas",
                columns: new[] { "quadro_id", "excluida", "posicao" });

            migrationBuilder.CreateIndex(
                name: "ix_colunas_usuario_seq",
                table: "colunas",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "ix_compromissos_usuario_espaco_inicio",
                table: "compromissos",
                columns: new[] { "usuario_id", "espaco_de_trabalho_id", "excluido", "data_de_inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_compromissos_usuario_seq",
                table: "compromissos",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "ix_espacos_usuario_excluido",
                table: "espacos_de_trabalho",
                columns: new[] { "usuario_id", "excluido" });

            migrationBuilder.CreateIndex(
                name: "ix_espacos_usuario_seq",
                table: "espacos_de_trabalho",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "ix_etiquetas_usuario_espaco_excluida",
                table: "etiquetas",
                columns: new[] { "usuario_id", "espaco_de_trabalho_id", "excluida" });

            migrationBuilder.CreateIndex(
                name: "ix_etiquetas_usuario_seq",
                table: "etiquetas",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "ix_lembretes_usuario_ativo_disparo",
                table: "lembretes",
                columns: new[] { "usuario_id", "excluido", "ativo", "data_hora_disparo" });

            migrationBuilder.CreateIndex(
                name: "ix_lembretes_usuario_seq",
                table: "lembretes",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "ix_ops_sync_usuario_operacao",
                table: "operacoes_sincronizacao_processadas",
                columns: new[] { "usuario_id", "id_operacao" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_preferencias_usuario",
                table: "preferencias_visuais",
                column: "usuario_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_quadros_usuario_espaco_excluido",
                table: "quadros",
                columns: new[] { "usuario_id", "espaco_de_trabalho_id", "excluido" });

            migrationBuilder.CreateIndex(
                name: "ix_quadros_usuario_seq",
                table: "quadros",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "IX_tarefa_etiquetas_etiqueta_id",
                table: "tarefa_etiquetas",
                column: "etiqueta_id");

            migrationBuilder.CreateIndex(
                name: "ix_tarefas_kanban",
                table: "tarefas",
                columns: new[] { "usuario_id", "quadro_id", "coluna_id", "posicao" });

            migrationBuilder.CreateIndex(
                name: "ix_tarefas_usuario_espaco_excluida_prazo",
                table: "tarefas",
                columns: new[] { "usuario_id", "espaco_de_trabalho_id", "excluida", "data_de_prazo" });

            migrationBuilder.CreateIndex(
                name: "ix_tarefas_usuario_seq",
                table: "tarefas",
                columns: new[] { "usuario_id", "sequencia_de_alteracao" });

            migrationBuilder.CreateIndex(
                name: "ix_tokens_hash",
                table: "tokens_de_atualizacao",
                column: "hash_token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tokens_usuario_familia",
                table: "tokens_de_atualizacao",
                columns: new[] { "usuario_id", "familia_id" });

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "usuarios",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "usuarios",
                column: "NormalizedUserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "anexos");

            migrationBuilder.DropTable(
                name: "anotacoes");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "colunas");

            migrationBuilder.DropTable(
                name: "compromissos");

            migrationBuilder.DropTable(
                name: "espacos_de_trabalho");

            migrationBuilder.DropTable(
                name: "lembretes");

            migrationBuilder.DropTable(
                name: "operacoes_sincronizacao_processadas");

            migrationBuilder.DropTable(
                name: "preferencias_visuais");

            migrationBuilder.DropTable(
                name: "tarefa_etiquetas");

            migrationBuilder.DropTable(
                name: "tokens_de_atualizacao");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "quadros");

            migrationBuilder.DropTable(
                name: "etiquetas");

            migrationBuilder.DropTable(
                name: "tarefas");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropSequence(
                name: "kairo_sequencia_alteracao");
        }
    }
}
