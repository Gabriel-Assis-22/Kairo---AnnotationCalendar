# ADR 008 — Responsividade Mobile-First para Web e Android

## Contexto
O Kairo precisa oferecer boa experiencia desde celulares compactos (320 px) ate monitores Desktop (1440 px+) sem criar bases de codigo separadas.

## Decisao
Adotar layout mobile-first adaptativo:
- Abaixo de 840 px: cabecalho compacto + barra inferior fixa (`safe-area-inset` e areas de toque >= 44 px), Kanban com seletor por coluna e calendario priorizando agenda diaria.
- A partir de 840 px: sidebar fixa, Kanban multi-coluna e calendario amplo ao lado da agenda.
- Alternativa obrigatoria ao drag-and-drop no Kanban via seletor de coluna e botoes de reordenacao.
- Foco visivel (`:focus-visible`), HTML semantico e tratamento do botao Voltar no Android via `@capacitor/app`.

## Consequencias
- Zero rolagem horizontal acidental e uso confortavel tanto com teclado/mouse quanto com toque no Android.
