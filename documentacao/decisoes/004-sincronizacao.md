# ADR 004 — Protocolo de Sincronizacao Push/Pull, Idempotencia e Conflitos

## Contexto
Operacoes offline podem ser reenviadas em redes instaveis e dois dispositivos podem alterar o mesmo registro concorrentemente.

## Decisao
- **Push em lotes** (`POST /api/v1/sincronizacao/push`, ate 50 operacoes) com **idempotencia** por `(UsuarioId, IdOperacao)` em `operacoes_sincronizacao_processadas`.
- **Pull incremental por cursor** (`GET /api/v1/sincronizacao/pull?cursor={seq}&limite=100`) usando a sequencia monotonica `kairo_sequencia_alteracao` do servidor.
- **Politica de conflitos do MVP:** mescla segura em campos disjuntos (via `CamposAlterados`), ultima alteracao valida em campos simples, precedencia da exclusao logica contra reativacao silenciosa e **preservacao de copia conflitante em anotacoes extensas** (`EhCopiaDeConflito = true`).
- **Retry:** espera exponencial com jitter (5s a 5m, limite de 5 tentativas automaticas + reenvio manual).

## Consequencias
- Zero duplicacao em reenvios e zero perda silenciosa de texto em anotacoes.
- Nao depende da precisao do relogio local do celular como fonte absoluta da verdade.
