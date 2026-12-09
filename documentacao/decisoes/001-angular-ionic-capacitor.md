# ADR 001 — Angular, Ionic e Capacitor (Web e Android)

## Contexto
O Kairo precisa oferecer uma experiencia consistente na Web (incluindo PWA instalavel) e como aplicativo Android instalavel com acesso a SQLite, armazenamento seguro de tokens, status de rede e notificacoes locais, mantido por uma unica pessoa.

## Decisao
Adotar **Angular 20 LTS** (standalone components + Signals + lazy loading) com **Ionic 9** e **Capacitor 8** exclusivamente para **Web e Android**.

## Consequencias
- Unica base de codigo frontend para Web e Android.
- iOS permanece explicitamente fora do escopo inicial (sem pasta `ios/`, Xcode ou dependencias iOS).
- Reducao expressiva do custo de manutencao por pessoa unica.
