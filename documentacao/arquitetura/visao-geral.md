# Visao Geral da Arquitetura — Kairo (MVP)

## Topologia

```text
Angular Web / PWA (Vercel)  ─────┐
                                 ├── HTTPS (JSON / FormData) ──► Kairo.Api (.NET 10 / Render Docker) ──► PostgreSQL
Android / Capacitor (APK/Play) ──┘                                   │
                                                                     ▼
                                                                 Kairo.Core
                                                         (Monolito Modular + EF Core)
```

## Backend (`aplicacoes/backend`)

Monolito modular compacto composto por dois projetos:

- **`Kairo.Api`**: camada HTTP fina (Controllers, JWT Bearer, CORS explicito, Rate Limiting, `CorrelacaoEExcecaoMiddleware` com `ProblemDetails`, Swagger/OpenAPI, Serilog, OpenTelemetry e Health Checks `/health/live` e `/health/ready`).
- **`Kairo.Core`**: entidades com invariantes protegidas, enumeradores, DTOs explicitos (`*Request`/`*Response`), validadores FluentValidation, interfaces nas fronteiras relevantes, servicos, mapeadores explicitos, repositorios EF Core, `KairoDbContext`, migrations PostgreSQL e `ServicoDeSincronizacao`.

## Frontend (`aplicacoes/frontend`)

Organizado por funcionalidades em `src/app/`:
- `nucleo/`: autenticacao, plataforma (Capacitor/Network/SecureStorage/LocalNotifications), interceptador HTTP, tema, estado reativo (Signals) e sincronizacao.
- `dados/`: persistencia local (`IndexedDB` na Web e `SQLite` no Android), contratos/implementacoes de repositorios e cliente remoto HTTP.
- `funcionalidades/`: `autenticacao`, `inicio`, `tarefas`, `quadro`, `calendario`, `anotacoes`, `lembretes` (incluindo espacos de trabalho) e `preferencias`.
- `compartilhado/`: modelos de dominio, utilitarios e componente reutilizavel `PainelAnexosComponent`.
- `layout/`: `ShellPrincipalComponent` adaptativo (sidebar Desktop + header/tabs Mobile).
