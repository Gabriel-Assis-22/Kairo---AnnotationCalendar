# ADR 005 — Distribuicao Android (APK Assinado e Evolucao para Google Play)

## Contexto
A primeira fase sera validada por cerca de dez testadores em aparelhos Android reais, evoluindo posteriormente para a faixa de teste interno da Google Play.

## Decisao
Manter fluxo padrao de build Angular -> `npx cap sync android` -> Gradle release assinado com chave oficial fora do repositorio (via variaveis de ambiente locais ou GitHub Secrets), controlando `versionCode` e `versionName` semantico (`0.1.0`). API versionada em `/api/v1/` com evolucoes aditivas para suportar ao menos a versao anterior do APK.

## Consequencias
- Nenhuma keystore ou senha e versionada no Git.
- Distribuicao inicial simples por APK assinado em link privado, sem mecanismo inseguro de autoatualizacao externa.
