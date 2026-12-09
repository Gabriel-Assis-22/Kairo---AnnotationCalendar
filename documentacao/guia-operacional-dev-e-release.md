# Guia Rapido — Desenvolvimento, Android Studio e Publicacao de APK

Guia pratico de consulta rapida para rodar o Kairo no dia a dia em terminais separados, testar no celular via Android Studio e gerar novas versoes do APK assinado.

> **Seguranca:** nunca salve senhas reais, tokens ou a `.keystore` dentro do repositorio Git.

---

## 1. Desenvolvimento Local (3 Terminais)

Abra 3 terminais na raiz do repositorio (`C:\Users\gabri\Documents\GitHub\Kairo - AnnotationCalendar`) e execute nesta ordem:

### Terminal 1 — Banco PostgreSQL (Docker / WSL)

```bash
docker compose --env-file .env -f infraestrutura/compose.yaml up postgres
```
Aguarde aparecer `database system is ready to accept connections`.

### Terminal 2 — Migrations + API (.NET 10)

Aplique migrations apenas quando houver nova migration ou na primeira vez *(pare a API com `Ctrl + C` antes de rodar `dotnet ef`)*:

```powershell
dotnet ef database update --project aplicacoes/backend/Kairo.Core/Kairo.Core.csproj --startup-project aplicacoes/backend/Kairo.Api/Kairo.Api.csproj
```

Inicie a API (le o `.env` automaticamente e sobe em `http://localhost:5080`):

```powershell
dotnet run --project aplicacoes/backend/Kairo.Api/Kairo.Api.csproj
```

URLs de verificacao local:
- Health Check: `http://localhost:5080/health/ready`
- Swagger / OpenAPI: `http://localhost:5080/swagger`

### Terminal 3 — Frontend Web (Angular + Ionic)

```powershell
cd aplicacoes/frontend
npm start
```

Acesse: `http://localhost:4200`

---

## 2. Testar no Celular via Android Studio + Cabo USB

Mantenha os **Terminais 1 e 2 rodando** (PostgreSQL + API local na porta `5080`).

### No PowerShell do notebook

1. Conecte o celular no cabo USB (Depuracao USB ativa) e ative o tunel reverso para a porta `5080`:
   ```powershell
   & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" devices
   & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" reverse tcp:5080 tcp:5080
   ```
   *(Se aparecer `unauthorized`, desbloqueie o celular e toque em **Permitir**. Sempre que tirar e recolocar o cabo, rode o `adb reverse` novamente.)*

2. Compile o frontend em modo **development** (apontando para `http://localhost:5080/api/v1`) e sincronize o Android:
   ```powershell
   cd "C:\Users\gabri\Documents\GitHub\Kairo - AnnotationCalendar\aplicacoes\frontend"
   npm run android:sync:dev
   ```

3. Abra o projeto no Android Studio (se ainda nao estiver aberto):
   ```powershell
   npx cap open android
   ```

### Dentro do Android Studio

1. Confirme que a pasta aberta e `aplicacoes\frontend\android`.
2. Aguarde o **Gradle Sync** terminar.
3. No topo, selecione **`app`** e o **seu celular fisico** e clique em **Run ▶** (`Shift + F10`).
4. Para ver logs de erro JS/rede no Logcat, filtre por **`Console`** ou **`chromium`**.

---

## 3. Publicar Nova Versao do APK Assinado (Producao / Google Drive)

### Checklist antes de gerar o APK

1. Confirme que `aplicacoes/frontend/src/environments/environment.prod.ts` aponta para a URL real da API na Render (`https://kairo-api-u1i6.onrender.com/api/v1`).
2. Abra `aplicacoes/frontend/android/app/build.gradle` e **incremente a versao** (obrigatorio para o Android atualizar por cima sem desinstalar o app anterior):
   ```gradle
   versionCode 2        // aumente sempre +1 (1 -> 2 -> 3...)
   versionName "0.2.0"  // versao semantica exibida ao usuario
   ```

### Comandos no PowerShell

1. Gerar build de **producao** e sincronizar com o Android:
   ```powershell
   cd "C:\Users\gabri\Documents\GitHub\Kairo - AnnotationCalendar\aplicacoes\frontend"
   npm run android:sync
   ```

2. Definir Java do Android Studio + credenciais da `.keystore` e compilar o APK assinado:
   ```powershell
   $env:JAVA_HOME="C:\Program Files\Android\Android Studio\jbr"
   $env:KAIRO_KEYSTORE_PATH="C:\Users\gabri\kairo-chaves\kairo-release.keystore"
   $env:KAIRO_KEYSTORE_PASSWORD="SUA_SENHA_DA_KEYSTORE"
   $env:KAIRO_KEY_ALIAS="kairo"
   $env:KAIRO_KEY_PASSWORD="SUA_SENHA_DA_KEYSTORE"

   cd "C:\Users\gabri\Documents\GitHub\Kairo - AnnotationCalendar\aplicacoes\frontend\android"
   .\gradlew.bat assembleRelease --console=plain
   ```

3. Abrir a pasta do APK gerado:
   ```powershell
   explorer "C:\Users\gabri\Documents\GitHub\Kairo - AnnotationCalendar\aplicacoes\frontend\android\app\build\outputs\apk\release"
   ```

4. Copie `app-release.apk`, renomeie para `kairo-vX.Y.Z.apk` e suba no **Google Drive** com o link compartilhado para os testadores.

---

## 4. Deploy em Producao (Render e Vercel)

- **Backend (Render)** e **Frontend (Vercel)** fazem deploy automaticamente a cada `git push` na branch `main`.
- **Quando houver nova migration EF Core**, aplique no banco da Render pelo seu notebook usando a **External Database URL**:
  ```powershell
  $env:ConnectionStrings__Padrao="COLE_A_EXTERNAL_DATABASE_URL_DA_RENDER"
  dotnet ef database update --project aplicacoes/backend/Kairo.Core/Kairo.Core.csproj --startup-project aplicacoes/backend/Kairo.Api/Kairo.Api.csproj
  ```
- **URLs atuais de producao:**
  - API (Render): `https://kairo-api-u1i6.onrender.com`
  - Web (Vercel): `https://kairo-annotation-calendar.vercel.app`

---

## 5. Solucao Rapida de Problemas Comuns

| Sintoma | Solucao |
|---|---|
| `dotnet ef` falha com `Build failed` | Pare a API local (`Ctrl + C` no Terminal 2) e rode `dotnet ef` novamente. |
| Celular nao fala com a API local | Rode `& "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" reverse tcp:5080 tcp:5080`. |
| `adb devices` mostra `unauthorized` | Desbloqueie o celular e aceite "Permitir depuracao USB", ou rode `adb kill-server` e `adb devices`. |
| Botao **Run ▶** cinza no Android Studio | Abra exatamente a pasta `aplicacoes\frontend\android` e clique em **File → Sync Project with Gradle Files**. |
| `keytool` ou `java` nao reconhecido | Use o JBR do Android Studio: `$env:JAVA_HOME="C:\Program Files\Android\Android Studio\jbr"`. |
