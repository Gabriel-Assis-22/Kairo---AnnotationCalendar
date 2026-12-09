# Protocolo de Sincronizacao Offline-First — Kairo

## 1. Fluxo Local

1. Usuario realiza uma criacao, edicao, conclusao, movimentacao ou exclusao.
2. O cliente valida os dados localmente e gera UUID v4 no cliente para novos registros.
3. A alteracao e salva primeiro no banco local (`IndexedDB` na Web ou `SQLite` no Android).
4. Os Signals do `EstadoKairoService` atualizam a interface imediatamente (< 100 ms).
5. Uma `OperacaoDeSincronizacao` entra na tabela `fila_sincronizacao` com `estado = 'Pendente'`.
6. Se houver conexao, o `SincronizacaoService` agenda o envio com debounce de 1,5 s.

## 2. Push Idempotente (`POST /api/v1/sincronizacao/push`)

- Envia lotes de ate **50 operacoes** ordenadas cronologicamente.
- Cada operacao carrega `idOperacao` unico, `dispositivoId`, `tipoEntidade`, `entidadeId`, `tipoOperacao`, `versaoEsperada`, `camposAlterados` e `payload`.
- O servidor consulta `operacoes_sincronizacao_processadas (usuario_id, id_operacao)`:
  - Se ja existir, retorna `JaProcessada` sem duplicar nem reaplicar.
  - Caso contrario, valida ownership/regras, aplica a operacao, incrementa `versao`, atribui novo `sequencia_de_alteracao` via `nextval('kairo_sequencia_alteracao')` e grava o registro de idempotencia na mesma transacao.

## 3. Pull Incremental por Cursor (`GET /api/v1/sincronizacao/pull`)

- Utiliza a sequencia global monotonica do PostgreSQL (`cursor`), independente do relogio do dispositivo.
- Retorna ate **100 alteracoes** por pagina entre todas as 10 entidades sincronizaveis (incluindo registros com exclusao logica `excluida/excluido = true`).
- O cliente repete o pull enquanto `temMais = true` e persiste o `novoCursor` em `@capacitor/preferences`.

## 4. Politica de Conflitos (MVP)

- **Campos diferentes em `Tarefa`:** mescla controlada pelos `camposAlterados`.
- **Mesmo campo simples:** ultima alteracao valida processada pelo servidor vence com incremento de versao (`ConflitoMesclado`).
- **Exclusao concorrente:** registro ja excluido logicamente no servidor nao e reativado silenciosamente por edicao antiga (`Rejeitada`).
- **Anotacoes extensas:** quando `versaoEsperada < versaoAtual` e o conteudo difere, o servidor preserva a anotacao atual e grava a versao divergente como nova `Anotacao` com `ehCopiaDeConflito = true` e sufixo `(Conflito dd/MM HH:mm)` (`ConflitoCopiaCriada`).

## 5. Anexos Offline

- Arquivos de ate 5 MB anexados offline sao salvos localmente em `anexos` + `anexos_binarios` com `pendenteEnvio = true`.
- Ao sincronizar online, `SincronizacaoService` envia primeiro os binarios pendentes via `POST /api/v1/anexos` (multipart) e limpa o binario temporario local apos confirmacao.
