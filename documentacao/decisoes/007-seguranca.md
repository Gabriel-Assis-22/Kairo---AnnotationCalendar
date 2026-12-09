# ADR 007 — Seguranca Transversal (API, Web e Android)

## Contexto
A aplicacao manipula dados pessoais sincronizados offline e precisa atender as recomendacoes da OWASP Top 10 e OWASP API Security Top 10 sem adicionar complexidade excessiva.

## Decisao
- Autenticacao baseada em ASP.NET Core Identity com lockout apos 5 tentativas invalidas.
- Access token JWT curto (15 min) mantido **exclusivamente em memoria** no cliente.
- Refresh token opaco (30 dias) salvo apenas como hash SHA-256 no PostgreSQL, com rotacao e deteccao de reutilizacao de familia; entregue via cookie `HttpOnly` na Web e `@aparajita/capacitor-secure-storage` no Android.
- `UsuarioId` obtido apenas das claims JWT validadas no servidor; toda operacao offline e revalidada integralmente no backend.
- Rate limiting em endpoints sensiveis e na API geral, CORS explicito, `ProblemDetails` sem vazar stack trace/SQL e Serilog sem gravar tokens ou conteudos sensiveis.
- Troca de conta limpa integralmente o banco local para impedir mistura de dados entre usuarios.

## Consequencias
- Nenhum segredo e versionado no Git ou armazenado em `localStorage`.
- Protecao efetiva contra IDOR/BOLA, forca bruta e sequestro de sessao.
