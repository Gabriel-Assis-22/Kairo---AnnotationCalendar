# ADR 010 — Validacao Manual na Primeira Entrega do MVP

## Contexto
Para acelerar a validacao do primeiro MVP mantido por uma unica pessoa, optou-se por adiar a construcao de suites de testes automatizados nesta entrega inicial.

## Decisao
Nao criar projetos de testes unitarios, integracao ou E2E nesta primeira fase. Validar a entrega com verificacoes tecnicas basicas (compilacao, lint, migration, OpenAPI, Health Check e sync Capacitor) somadas a um relatorio estruturado de testes manuais em `documentacao/testes/relatorio-testes-manuais-mvp.md`.

## Consequencias
- Entrega mais enxuta e focada no produto real.
- A separacao em interfaces de servico e repositorio permite introduzir testes automatizados futuramente sem reescrita arquitetural.
