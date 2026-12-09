# ADR 003 — Arquitetura Offline-First com IndexedDB e SQLite

## Contexto
Usuarios (especialmente estudantes em mobilidade) precisam consultar, criar, editar, concluir e excluir tarefas, compromissos, anotacoes, lembretes e anexos mesmo sem conexao com a internet.

## Decisao
Adotar **IndexedDB** na Web e **SQLite** (`@capacitor-community/sqlite`) no Android, encapsulados por contratos de repositorio por dominio. Identificadores UUID v4 sao gerados no cliente. Nenhuma entidade ou token e armazenado em `localStorage`.

## Consequencias
- Interface reage imediatamente (< 100 ms) lendo e gravando primeiro no banco local.
- Exclusoes utilizam exclusao logica para nao perder delecoes pendentes de sincronizacao.
- A camada de componentes permanece desacoplada do mecanismo de persistencia local.
