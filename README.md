# Kairo — Plataforma de Organizacao Pessoal Offline-First

Plataforma pessoal multiplataforma (**Web/PWA** e **Android**) que reune **Espacos de Trabalho**, **Tarefas**, **Etiquetas**, **Quadro Kanban**, **Calendario**, **Compromissos**, **Anotacoes**, **Lembretes**, **Anexos** e **Personalizacao Visual** (incluindo **Tema Glass** opcional), projetada para funcionar sem internet e sincronizar com seguranca ao reconectar.

> **Plataformas atendidas no MVP:** Web e Android. O iOS esta explicitamente fora do escopo inicial.

---

## 1. Arquitetura

```text
Angular Web / PWA (Vercel)  ─────┐
                                 ├── HTTPS ──► Kairo.Api (.NET 10 / Render Docker) ──► PostgreSQL
Android / Capacitor (APK/Play) ──┘                 │
                                                   └── Kairo.Core (Monolito Modular + EF Core)
```

- **Frontend (`aplicacoes/frontend`):** Angular 20 LTS, TypeScript, Ionic 9, Capacitor 8 (somente Android), Signals, SCSS com tokens 60-30-10, **IndexedDB** (Web) e **SQLite** (Android).
- **Backend (`aplicacoes/backend`):** `.NET 10 LTS`, ASP.NET Core Web API com Controllers finos, `Kairo.Core` (monolito modular), Entity Framework Core + Npgsql, ASP.NET Core Identity + JWT curto + Refresh Token com rotacao/revogacao, FluentValidation, ProblemDetails, OpenAPI/Swagger, Serilog, OpenTelemetry e Health Checks.
- **Banco de dados:** PostgreSQL (sem SQL Server; sem Dapper no MVP).

Mais detalhes em:
- [Guia Rapido de Desenvolvimento, Android Studio e APK](documentacao/guia-operacional-dev-e-release.md)
- [Visao Geral da Arquitetura](documentacao/arquitetura/visao-geral.md)
- [Protocolo de Sincronizacao](documentacao/sincronizacao/protocolo-sincronizacao.md)
- [Decisoes Arquiteturais (ADRs)](documentacao/decisoes/)
- [Relatorio de Testes Manuais do MVP](documentacao/testes/relatorio-testes-manuais-mvp.md)

---

## 2. Pre-requisitos

- **.NET SDK:** `10.0` (LTS)
- **EF Core CLI:** `dotnet tool install --global dotnet-ef`
- **Node.js:** `22+` (testado com `v24.15.0` e `npm 11`)
- **Docker Desktop:** para subir o PostgreSQL via `infraestrutura/compose.yaml`
- **Android Studio + Android SDK + cabo USB:** para testar o aplicativo Android no aparelho fisico

---

## 3. Configuracao Inicial (`.env`)

Todas as variaveis sensiveis e de ambiente ficam centralizadas em um arquivo **`.env`** na **raiz do repositorio** (ja ignorado no `.gitignore`).

1. Copie `.env.example` para `.env` na raiz do repositorio:
   ```powershell
   Copy-Item .env.example .env
   ```
2. Preencha os valores locais no `.env` (a API `Kairo.Api`, o `dotnet ef` e o `docker compose --env-file .env` leem automaticamente esse mesmo arquivo).

> **Seguranca:** nunca versione `.env`, `appsettings.*.json`, chaves JWT reais, connection strings, `google-services.json`, `*.keystore` ou `*.jks`. Em producao (Render/Vercel/CI), as variaveis sao configuradas diretamente no painel do provedor e tem prioridade sobre qualquer `.env`.

### Variaveis do `.env`

| Variavel | Descricao |
|---|---|
| `POSTGRES_DB` | Nome do banco PostgreSQL no container |
| `POSTGRES_USER` | Usuario do PostgreSQL |
| `POSTGRES_PASSWORD` | Senha local do PostgreSQL |
| `ASPNETCORE_ENVIRONMENT` | Ambiente da API (`Development` local) |
| `ConnectionStrings__Padrao` | Connection string PostgreSQL usada pela API e pelo `dotnet ef` |
| `Jwt__ChaveSecreta` | Chave HMAC-SHA256 aleatoria com pelo menos 32 caracteres (recomendado 64+) |
| `Jwt__Emissor` | Emissor JWT (`Kairo.Api`) |
| `Jwt__Audiencia` | Audiencia JWT (`Kairo.Clientes`) |
| `Jwt__ExpiracaoAccessTokenMinutos` | Validade do access token em minutos (`15`) |
| `Jwt__ExpiracaoRefreshTokenDias` | Validade do refresh token em dias (`30`) |
| `Cors__OrigensPermitidas__0..4` | Origens explicitas permitidas (Web e Capacitor Android) |
| `Cookies__SameSiteCrossSite` | `false` em desenvolvimento local; `true` em producao cross-site HTTPS |
| `Armazenamento__DiretorioAnexos` | Pasta local para gravacao de anexos (`armazenamento/anexos`) |
| `Armazenamento__TamanhoMaximoAnexoBytes` | Limite em bytes por anexo (`5242880` = 5 MB) |

---

## 4. Execucao Local em 3 Terminais (Fluxo Recomendado)

Abra 3 terminais na raiz do repositorio (`Kairo - AnnotationCalendar`) e execute na ordem abaixo:

### Terminal 1 — Banco de Dados PostgreSQL (Docker)

```powershell
docker compose --env-file .env -f infraestrutura/compose.yaml up postgres
```

Aguarde aparecer `database system is ready to accept connections` (mantenha este terminal aberto para acompanhar os logs do banco).

### Terminal 2 — Migrations + API ASP.NET Core (.NET 10)

Na primeira execucao (ou sempre que houver nova migration), aplique as migrations antes de subir a API:

```powershell
dotnet ef database update --project aplicacoes/backend/Kairo.Core/Kairo.Core.csproj --startup-project aplicacoes/backend/Kairo.Api/Kairo.Api.csproj
```

Em seguida, inicie a API (ela carrega o `.env` automaticamente e sobe em `http://localhost:5080` via `launchSettings.json`):

```powershell
dotnet run --project aplicacoes/backend/Kairo.Api/Kairo.Api.csproj
```

Verificacoes rapidas:
- Swagger / OpenAPI: `http://localhost:5080/swagger`
- Liveness: `http://localhost:5080/health/live`
- Readiness (PostgreSQL): `http://localhost:5080/health/ready`

### Terminal 3 — Frontend Web (Angular + Ionic)

```powershell
cd aplicacoes/frontend
npm install
npm start
```

Acesse `http://localhost:4200` no navegador.

---

## 5. Como Testar no Android (Android Studio via Cabo USB)

Com os **Terminais 1 e 2 rodando** (PostgreSQL + API em `http://localhost:5080`), siga o fluxo abaixo:

### Parte 1 — No terminal do notebook

1. Conecte o celular Android via cabo USB com **Depuracao USB** ativada (em *Configuracoes > Opcoes do desenvolvedor*) e aceite a permissao de depuracao na tela do celular.
2. Crie o tunel reverso USB para que `http://localhost:5080` no celular aponte para a API rodando no seu notebook:
   ```powershell
   adb devices
   adb reverse tcp:5080 tcp:5080
   ```
3. Compile o frontend em modo **development** (apontando para `http://localhost:5080/api/v1`) e sincronize com o projeto Android do Capacitor:
   ```powershell
   cd aplicacoes/frontend
   npm run android:sync:dev
   ```
4. Abra o projeto Android no Android Studio:
   ```powershell
   npx cap open android
   ```

### Parte 2 — Dentro do Android Studio

1. Aguarde o **Gradle Sync** terminar automaticamente (na primeira abertura pode levar alguns minutos para baixar dependencias Android).
2. Na barra superior, verifique se o **seu celular fisico** aparece selecionado no seletor de dispositivos (e nao um emulador).
3. Nenhuma alteracao manual de IP ou CORS e necessaria: o projeto ja possui `network_security_config.xml` liberando HTTP **somente para `localhost`/`127.0.0.1`** (mantendo HTTPS obrigatorio para qualquer dominio externo) e `adb reverse tcp:5080 tcp:5080` encaminha as chamadas diretamente para a API local.
4. Clique em **Run ▶** (ou `Shift + F10`) para compilar e instalar o Kairo no celular.
5. Para inspecionar logs do app: abra a aba **Logcat** no Android Studio ou acesse `chrome://inspect/#devices` no Chrome do notebook para inspecionar o WebView (Console, Network e SQLite/sync).

*(Sempre que alterar codigo no frontend e quiser refletir no celular, execute novamente `npm run android:sync:dev` e clique em **Run ▶** no Android Studio.)*

---

## 6. Builds de Producao, Implantacao e CI/CD

### Build Web (Vercel / PWA)

```powershell
cd aplicacoes/frontend
npm run lint
npm run build
```

Configure `src/environments/environment.prod.ts` com a URL publica da API na Render antes do deploy na Vercel (`Root Directory`: `aplicacoes/frontend`, `Output Directory`: `dist/kairo/browser`).

### Build Android Release Assinado (pos-validacao)

A geracao e distribuicao de APK/AAB assinado ficara para apos a conclusao dos testes manuais:
1. Compile producao e sincronize: `npm run android:sync`
2. Defina no ambiente (nunca no Git): `KAIRO_KEYSTORE_PATH`, `KAIRO_KEYSTORE_PASSWORD`, `KAIRO_KEY_ALIAS`, `KAIRO_KEY_PASSWORD`
3. Atualize `versionCode` e `versionName` em `aplicacoes/frontend/android/app/build.gradle`
4. Execute `./gradlew assembleRelease` (APK) ou `./gradlew bundleRelease` (AAB) dentro de `aplicacoes/frontend/android`.

### Pipelines CI/CD

- `.github/workflows/backend-ci.yml`
- `.github/workflows/web-ci.yml`
- `.github/workflows/android-ci.yml`

---

## 7. Limitacoes Conhecidas do MVP

- **Cold start na Render (plano gratuito):** a primeira requisicao apos inatividade pode demorar alguns segundos; o app exibe dados locais imediatamente e sincroniza com backoff exponencial.
- **Recuperacao de senha:** endpoint funcional com resposta neutra e rate limiting usando `IServicoDeEmail` (`ServicoDeEmailDesenvolvimento`) ate a configuracao de um provedor SMTP/transacional.
- **Testes automatizados:** ausentes nesta entrega inicial por decisao de escopo; use o checklist em [relatorio-testes-manuais-mvp.md](documentacao/testes/relatorio-testes-manuais-mvp.md).
- **iOS:** fora do escopo inicial.
