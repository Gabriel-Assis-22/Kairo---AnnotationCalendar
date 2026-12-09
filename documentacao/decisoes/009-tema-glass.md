# ADR 009 — Tema Glass como Opcao Visual com Fallback

## Contexto
O produto oferece um modo visual Glassmorphism (Tema Glass) opcional, compativel com tema claro, escuro e paletas globais, sem degradar desempenho em aparelhos Android intermediarios.

## Decisao
- Centralizar todas as cores e efeitos em CSS Custom Properties (`src/styles/tokens/` e `src/styles/temas/`) seguindo a referencia 60-30-10.
- Aplicar `backdrop-filter` **somente** em superficies estruturais por regiao (`.superficie-regional`: sidebar, barra superior/inferior e painel de modal), mantendo cards de listas longas e campos de formulario solidos e nitidos.
- Fornecer fallback automatico via `@supports not (backdrop-filter: blur(1px))`, preferencia manual `EfeitosReduzidos` e media queries `prefers-reduced-motion` / `prefers-reduced-transparency`.

## Consequencias
- Contraste e legibilidade preservados em todas as 4 paletas (`oceano`, `esmeralda`, `ambar`, `ametista`) nos modos claro e escuro.
- Rolagem suave preservada no Android intermediario.
