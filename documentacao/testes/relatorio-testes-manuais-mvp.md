# Relatorio de Testes Manuais — Kairo MVP (v0.1.0)

## Instrucoes de preenchimento

- **Situacoes permitidas:** `NaoExecutado`, `Aprovado`, `Reprovado`, `Bloqueado`, `NaoAplicavel`.
- **Regra obrigatoria:** nenhum cenario pode ser marcado como `Aprovado` sem execucao real. Todos os cenarios que dependem de interacao humana, navegador visual, rede offline, multiplos usuarios ou dispositivo Android fisico iniciam como `NaoExecutado`.
- Ao executar cada teste, preencha **Resultado obtido**, atualize **Situacao**, anexe/descreva **Evidencias** (prints, logs, versao do app/navegador) e registre **Observacoes** quando aplicavel.

### Resumo das validacoes tecnicas executadas pela IA (nao substituem testes manuais)

- Restauracao e compilacao Release do backend `.NET 10` (`Kairo.sln`): concluida com `0 avisos` e `0 erros`.
- Geracao da migration inicial EF Core PostgreSQL (`MigracaoInicial`) e validacao do script SQL idempotente (`631 linhas`): concluida.
- Inicializacao da `Kairo.Api` em ambiente local de verificacao: `/health/live` respondeu `Healthy` e `/swagger/v1/swagger.json` expôs `33` rotas.
- Lint (`eslint`) e build de producao Angular (`ng build --configuration production`): concluidos com `0 erros` e `0 avisos` (`145,87 kB` estimados no bundle inicial).
- Criacao e sincronizacao do projeto Capacitor Android (`aplicacoes/frontend/android`, sem pasta `ios/`): concluida com os 6 plugins nativos detectados.
- **Nao validado localmente por ausencia de ferramentas no ambiente atual:** `docker build`/`compose`, aplicacao real da migration em PostgreSQL ativo (`/health/ready`), compilacao Gradle de APK assinado e testes em aparelho Android real.

---

## 1. Autenticacao e Sessao

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| AUT-01 | Autenticacao | Cadastrar usuario | Alta | Web / Android | API e PostgreSQL ativos; tela `/entrar` aberta | Nome: "Ana Silva", Email: "ana@teste.kairo", Senha: "Password123" | 1. Selecionar aba "Criar conta". 2. Preencher nome, e-mail e senha. 3. Clicar em "Criar conta e entrar". | Conta criada, login imediato realizado, redirecionamento para `/app/inicio`, espaco padrao "Pessoal" e quadro "Quadro Principal" disponiveis. | - | NaoExecutado | - | - |
| AUT-02 | Autenticacao | Login valido | Alta | Web / Android | Usuario cadastrado (AUT-01) | Email: "ana@teste.kairo", Senha: "Password123" | 1. Abrir `/entrar`. 2. Preencher credenciais validas. 3. Clicar em "Entrar no Kairo". | Autenticacao concluida, access token mantido apenas em memoria, cookie HttpOnly (Web) ou Secure Storage (Android) gravado, dados sincronizados. | - | NaoExecutado | - | - |
| AUT-03 | Autenticacao | Login invalido e lockout | Alta | Web / Android | Usuario cadastrado | Email: "ana@teste.kairo", Senha incorreta (5x) | 1. Tentar login com senha incorreta 1 vez. 2. Repetir ate 5 tentativas invalidas. | Retorno 401 com mensagem neutra ("Credenciais invalidas."); apos 5 tentativas, conta bloqueada temporariamente (lockout Identity). | - | NaoExecutado | - | - |
| AUT-04 | Autenticacao | Logout e limpeza local | Alta | Web / Android | Usuario logado com dados locais | Conta Ana Silva | 1. Clicar em "Encerrar sessao". 2. Confirmar saida no modal. 3. Verificar IndexedDB/SQLite e redirecionamento. | Refresh token revogado, redirecionamento para `/entrar`, banco local limpo; se havia pendencias, modal exibiu alerta antes de confirmar. | - | NaoExecutado | - | - |
| AUT-05 | Autenticacao | Expiracao de access token e refresh automatico | Alta | Web / Android | Usuario logado ha mais de 15 min (ou access token expirado) | Sessao ativa de Ana Silva | 1. Aguardar expiracao do access token (15 min). 2. Criar ou sincronizar uma tarefa. | Interceptador renova automaticamente via `/autenticacao/renovar` com rotacao de refresh token e conclui a operacao sem deslogar. | - | NaoExecutado | - | - |
| AUT-06 | Autenticacao | Recuperacao de senha neutra | Media | Web / Android | Tela `/entrar` aberta | E-mail cadastrado e e-mail inexistente | 1. Abrir aba "Recuperar". 2. Informar e-mail existente e enviar. 3. Repetir com e-mail inexistente. | Ambos retornam exatamente a mesma mensagem neutra sem revelar se o e-mail existe no banco. | - | NaoExecutado | - | - |
| AUT-07 | Autenticacao | Troca de usuario e isolamento de dados | Critica | Web / Android | Dois usuarios cadastrados (Ana e Bruno) | Conta Ana (com tarefas criadas) e Conta Bruno | 1. Fazer login como Ana e criar tarefas/notas. 2. Sair e entrar como Bruno (ou logar com Bruno no mesmo aparelho). 3. Verificar todas as telas e banco local. | Nenhum dado de Ana aparece para Bruno; banco local foi integralmente limpo na troca de conta. | - | NaoExecutado | - | - |

---

## 2. Espacos de Trabalho

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| ESP-01 | Espacos de Trabalho | Criar e alternar espaco | Alta | Web / Android | Usuario autenticado | Nome: "Faculdade", Cor: "#0F766E" | 1. Abrir "Lembretes e Espacos". 2. Criar espaco "Faculdade". 3. Selecionar "Faculdade" no seletor do topo/sidebar. | Novo espaco criado, selecionado e sincronizado; listas de tarefas, quadros, notas e agenda exibem apenas itens do espaco ativo. | - | NaoExecutado | - | - |
| ESP-02 | Espacos de Trabalho | Impedir exclusao do espaco padrao e excluir secundario | Media | Web / Android | Espaco padrao "Pessoal" e espaco "Faculdade" criados | Espaco "Faculdade" | 1. Verificar que "Pessoal" nao exibe acao de exclusao. 2. Excluir "Faculdade". | "Pessoal" permanece protegido; "Faculdade" e excluido logicamente e foco retorna ao espaco padrao. | - | NaoExecutado | - | - |

---

## 3. Tarefas e Etiquetas

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| TAR-01 | Tarefas | Criar tarefa com prioridade, prazo e etiqueta | Alta | Web / Android | Usuario autenticado em `/app/tarefas` | Titulo: "Estudar Calculo II", Prioridade: Alta, Prazo: amanha 18:00, Etiqueta: "Provas" | 1. Criar etiqueta "Provas". 2. Clicar em "+ Nova tarefa". 3. Preencher campos, marcar horario e etiqueta. 4. Salvar. | Tarefa aparece imediatamente na lista, no Kanban, no Calendario (na data do prazo) e no Inicio. | - | NaoExecutado | - | - |
| TAR-02 | Tarefas | Editar tarefa | Alta | Web / Android | Tarefa TAR-01 existente | Novo titulo: "Estudar Calculo II - Cap. 4", Prioridade: Urgente | 1. Clicar em "Editar". 2. Alterar campos e salvar. | Alteracoes refletidas imediatamente em Lista, Kanban e Calendario. | - | NaoExecutado | - | - |
| TAR-03 | Tarefas | Concluir e reabrir tarefa | Alta | Web / Android | Tarefa aberta existente | Tarefa TAR-01 | 1. Clicar no circulo de conclusao. 2. Verificar riscado e coluna "Concluido". 3. Clicar novamente para reabrir. | Tarefa muda para `Concluida` com `dataDeConclusao` e depois retorna para `Pendente` ao reabrir. | - | NaoExecutado | - | - |
| TAR-04 | Tarefas | Excluir tarefa (exclusao logica) | Alta | Web / Android | Tarefa existente | Tarefa de teste | 1. Clicar em "Excluir". 2. Sincronizar e verificar no banco/outro cliente. | Tarefa desaparece da interface e permanece marcada com `excluida = true` no PostgreSQL. | - | NaoExecutado | - | - |
| TAR-05 | Tarefas | Filtrar e ordenar tarefas | Media | Web / Android | Pelo menos 4 tarefas com prioridades/prazos/etiquetas distintos | Filtros: Situacao, Prioridade, Etiqueta, Busca e Ordenacao | 1. Combinar filtros de situacao, prioridade e etiqueta. 2. Testar busca textual. 3. Alternar ordenacao por prazo, prioridade, titulo e recentes. | Lista reflete exatamente os criterios escolhidos sem erros ou duplicacoes. | - | NaoExecutado | - | - |
| TAR-06 | Tarefas | Validar campos obrigatorios | Media | Web / Android | Modal de tarefa aberto | Titulo vazio "" | 1. Tentar salvar tarefa sem titulo. | Formulario impede gravacao e exibe alerta claro de erro. | - | NaoExecutado | - | - |

---

## 4. Quadro Kanban

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| KAN-01 | Kanban | Visualizar tarefas nas colunas e criar quadro/coluna | Alta | Web / Android | Usuario em `/app/quadro` | Quadro: "Semestre 2026", Coluna: "Revisao" | 1. Criar novo quadro. 2. Adicionar coluna "Revisao". 3. Criar tarefa rapida dentro de "A Fazer". | Quadro e colunas exibidos corretamente; tarefa criada aparece tambem em `/app/tarefas`. | - | NaoExecutado | - | - |
| KAN-02 | Kanban | Mover cartao por drag-and-drop (Desktop) | Media | Web Desktop | >= 840 px com tarefas em "A Fazer" | Tarefa de teste | 1. Arrastar cartao de "A Fazer" para "Em Andamento". 2. Arrastar para "Concluido". | Cartao muda de coluna; ao cair em "Concluido", situacao atualiza para `Concluida`. | - | NaoExecutado | - | - |
| KAN-03 | Kanban | Mover e reordenar sem drag-and-drop (Mobile/Acessibilidade) | Alta | Android / Web Mobile | Tela < 840 px ou navegacao por teclado | 2 tarefas na coluna "A Fazer" | 1. Alternar colunas pelos botoes pill superiores. 2. Usar o `<select>` do cartao para mover para "Em Andamento". 3. Usar botoes `↑` / `↓` para reordenar. | Movimentacao e reordenacao funcionam integralmente sem depender de arrastar. | - | NaoExecutado | - | - |

---

## 5. Compromissos e Calendario

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| CAL-01 | Compromissos | Criar compromisso com horario e dia inteiro | Alta | Web / Android | Usuario em `/app/calendario` | 1) "Prova de Algoritmos" 14:00-16:00 Sala 204; 2) "Feriado Academico" Dia inteiro | 1. Clicar em "+ Compromisso". 2. Criar compromisso com horario e local. 3. Criar compromisso marcado como dia inteiro. | Ambos aparecem na grade mensal (contador de itens no dia) e na lista da agenda diaria. | - | NaoExecutado | - | - |
| CAL-02 | Compromissos | Editar e excluir compromisso | Alta | Web / Android | Compromisso CAL-01 existente | Alterar local para "Lab 02" e depois excluir | 1. Clicar em "Editar", alterar local e salvar. 2. Clicar em "Excluir". | Edicao refletida na agenda e exclusao logica sincronizada corretamente. | - | NaoExecutado | - | - |
| CAL-03 | Calendario | Visualizar tarefas e compromissos juntos | Alta | Web / Android | Tarefa com prazo + Compromisso na mesma data | Data de hoje/amanha | 1. Selecionar a data na grade mensal. 2. Verificar secoes "Compromissos" e "Tarefas com prazo". | Ambos exibidos sobre os mesmos dados locais sem duplicacao; concluir tarefa pela agenda atualiza Lista e Kanban. | - | NaoExecutado | - | - |
| CAL-04 | Compromissos | Validar data/horario invalido | Media | Web / Android | Modal de compromisso aberto | Inicio: 15:00, Termino: 13:00 | 1. Informar termino anterior ao inicio e salvar. | Formulario bloqueia salvamento e exibe alerta de erro de datas. | - | NaoExecutado | - | - |

---

## 6. Anotacoes

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| ANO-01 | Anotacoes | Criar, editar e excluir anotacao | Alta | Web / Android | Usuario em `/app/anotacoes` | Titulo: "Resumo Redes", Conteudo: texto extenso | 1. Clicar em "+ Nova anotacao", preencher e salvar. 2. Editar conteudo e salvar. 3. Excluir uma nota de teste. | Criacao, edicao e exclusao logica persistidas localmente e sincronizadas. | - | NaoExecutado | - | - |
| ANO-02 | Anotacoes | Consultar e editar anotacao offline | Alta | Web / Android | Nota criada e sincronizada previamente | Dispositivo em modo aviao / offline | 1. Desativar internet. 2. Abrir `/app/anotacoes`, ler e editar nota. 3. Reconectar e sincronizar. | Leitura e edicao funcionam normalmente offline e sincronizam apos retorno da rede. | - | NaoExecutado | - | - |
| ANO-03 | Anotacoes | Tratar conflito preservando versao divergente | Critica | Web + Android (2 clientes) | Mesma nota aberta em dois clientes com versao 1 | Cliente A edita para "Texto A"; Cliente B offline edita para "Texto B" | 1. Sincronizar Cliente A primeiro (versao 2 no servidor). 2. Reconectar e sincronizar Cliente B (esperava versao 1). | Servidor preserva "Texto A" na nota original e cria automaticamente nova nota com badge "Conflito preservado" contendo "Texto B", sem perda de texto. | - | NaoExecutado | - | - |

---

## 7. Lembretes e Anexos

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| LEM-01 | Lembretes | Criar lembrete avulso e vinculado | Alta | Web / Android | Usuario autenticado | Lembrete avulso para daqui a 2 min + lembrete dentro de uma tarefa | 1. Criar lembrete em `/app/lembretes`. 2. Editar uma tarefa e adicionar lembrete inline. 3. Aguardar horario vencer e verificar `/app/inicio` e notificacao local no Android. | Lembrete agendado localmente (LocalNotifications no Android), exibido como vencido no Inicio e marcavel como concluido. | - | NaoExecutado | - | - |
| ANX-01 | Anexos | Anexar, baixar e excluir arquivo (online e offline) | Alta | Web / Android | Tarefa ou Anotacao existente | Arquivo PDF ou PNG <= 5 MB | 1. Abrir edicao da tarefa/anotacao. 2. Anexar PDF online e baixar. 3. Desativar rede, anexar imagem offline, reconectar e sincronizar. 4. Remover anexo. | Upload, download (com `Content-Disposition` e `nosniff`), envio postergado do anexo offline e exclusao funcionam corretamente. | - | NaoExecutado | - | - |
| ANX-02 | Anexos | Rejeitar arquivo maior que 5 MB ou extensao nao permitida | Alta | Web / Android | Painel de anexos aberto | Arquivo > 5 MB ou `.exe`/`.bat` | 1. Tentar anexar arquivo acima de 5 MB na UI. 2. Enviar extensao proibida diretamente na API via HTTP. | Frontend bloqueia arquivo > 5 MB; API rejeita extensao/Content-Type fora da allowlist com 422/400. | - | NaoExecutado | - | - |

---

## 8. Funcionamento Offline e Fila de Sincronizacao

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| OFF-01 | Offline | Abrir app sem conexao e consultar dados locais | Critica | Android / Web PWA | Usuario ja logado e sincronizado previamente | Modo aviao / DevTools Offline | 1. Fechar app completamente. 2. Ativar modo aviao. 3. Abrir o aplicativo novamente. | App abre sem bloquear na API, exibe status "Offline" e mostra todos os dados previamente sincronizados. | - | NaoExecutado | - | - |
| OFF-02 | Offline | Criar, editar, concluir e excluir offline | Critica | Android / Web | App aberto sem conexao | 1 tarefa nova, 1 edicao, 1 conclusao, 1 exclusao | 1. Executar as 4 operacoes offline. 2. Abrir `/app/preferencias` e inspecionar "Operacoes na fila". | UI atualiza instantaneamente (< 100 ms) e a fila exibe as 4 operacoes `Pendente`. | - | NaoExecutado | - | - |
| OFF-03 | Offline | Reconectar e sincronizar automaticamente | Critica | Android / Web | Fila com pendencias de OFF-02 | Conexao restaurada | 1. Restabelecer internet. 2. Aguardar sincronizacao automatica (ou clicar "Sincronizar agora"). | Status muda para "Sincronizando..." e depois "Sincronizado"; fila zera e PostgreSQL reflete todas as operacoes. | - | NaoExecutado | - | - |
| OFF-04 | Offline | Reenviar apos falha de servidor | Alta | Web / Android | API temporariamente indisponivel com operacoes pendentes | API parada e depois reiniciada | 1. Criar tarefa com API fora do ar. 2. Verificar registro `ComFalha` e mensagem de erro na fila. 3. Subir API e clicar em "Reenviar fila pendente". | Nenhuma alteracao e perdida; reenvio conclui sincronizacao com sucesso. | - | NaoExecutado | - | - |

---

## 9. Conflitos e Idempotencia

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| CNF-01 | Conflitos | Alteracao concorrente em dois clientes | Alta | Web + Android | Mesma tarefa em dois clientes | Cliente A muda prioridade; Cliente B offline muda titulo | 1. Sincronizar Cliente A. 2. Sincronizar Cliente B. 3. Verificar estado final nos dois clientes apos pull. | Campos diferentes mesclados corretamente com versao incrementada e estado convergente nos dois clientes. | - | NaoExecutado | - | - |
| CNF-02 | Conflitos | Excluir registro alterado offline em outro cliente | Alta | Web + Android | Mesma tarefa em dois clientes | Cliente A exclui; Cliente B offline edita | 1. Cliente A exclui e sincroniza. 2. Cliente B edita offline e sincroniza depois. | Registro excluido nao reaparece silenciosamente; servidor rejeita reativacao e cliente B reflete exclusao apos pull. | - | NaoExecutado | - | - |
| CNF-03 | Conflitos | Reenvio da mesma operacao (idempotencia) | Critica | API / Cliente | Mesmo `idOperacao` enviado duas vezes em `POST /api/v1/sincronizacao/push` | Payload valido de criacao de tarefa | 1. Enviar lote push com `idOperacao = X`. 2. Reenviar exatamente o mesmo `idOperacao = X`. | Primeira resposta retorna `Aplicada`; segunda retorna `JaProcessada` e apenas 1 tarefa existe no banco (zero duplicacao). | - | NaoExecutado | - | - |

---

## 10. Responsividade e Experiencia Multiplataforma

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| RES-01 | Responsividade | Validacao de larguras Web (320, 375, 768, 1024, 1440 px) | Alta | Chrome / Edge | App Web aberto com dados em todas as telas | Viewports: 320px, 375px, 768px, 1024px, 1440px | 1. Percorrer Inicio, Tarefas, Kanban, Calendario, Anotacoes, Lembretes e Preferencias em cada viewport. 2. Verificar barra lateral (>= 840px) vs barra inferior (< 840px). | Zero rolagem horizontal acidental em 320px+; textos legiveis, botoes acessiveis e navegacao coerente em todas as larguras. | - | NaoExecutado | - | - |
| RES-02 | Responsividade | Android real em retrato, teclado virtual e botao Voltar | Alta | Android real | APK instalado em aparelho Android | Orientacao retrato | 1. Abrir formularios com teclado virtual aberto. 2. Navegar entre telas e pressionar o botao/gesto Voltar do Android. 3. Verificar recortes (`safe-area-inset`). | Campos permanecem visiveis acima do teclado, botao Voltar retorna a rota anterior (e minimiza na raiz), areas seguras respeitadas. | - | NaoExecutado | - | - |
| RES-03 | Responsividade | Navegacao por teclado e foco visivel na Web | Media | Chrome / Edge | App Web aberto | Teclas Tab, Shift+Tab, Enter, Space | 1. Navegar pelos menus, filtros e formularios apenas via teclado. | Foco visivel (`:focus-visible`) evidente em todos os controles interativos, sem armadilhas de teclado. | - | NaoExecutado | - | - |

---

## 11. Tema Glass e Personalizacao Visual

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| GLS-01 | Tema Glass | Ativar/desativar Tema Glass em Claro, Escuro e Sistema | Alta | Web / Android | Usuario em `/app/preferencias` | Combinacoes Claro/Escuro/Sistema x Padrao/Glass | 1. Alternar modo Claro, Escuro e Sistema. 2. Ativar e desativar Tema Glass. 3. Recarregar app. | Mudanca aplicada globalmente via tokens; preferencia persistida localmente e sincronizada. | - | NaoExecutado | - | - |
| GLS-02 | Tema Glass | Validar 4 paletas e contraste em campos, menus, modais, Kanban e calendario | Alta | Web / Android | Tema Glass ativo | Paletas: Oceano, Esmeralda, Ambar, Ametista | 1. Testar cada paleta no modo Claro e Escuro com Glass ativo. 2. Abrir modais, preencher inputs, checar alertas e indicador de sync. | Textos, inputs, alertas e badges permanecem nitidos e legiveis; blur restrito a superficies regionais. | - | NaoExecutado | - | - |
| GLS-03 | Tema Glass | Desempenho em Android intermediario, EfeitosReduzidos e fallback sem backdrop-filter | Alta | Android real / Web | Lista com 50+ tarefas e Tema Glass ativo | Aparelho Android intermediario; checkbox `Efeitos reduzidos`; navegador sem `backdrop-filter` | 1. Rolar listas e Kanban com Glass ativo no Android. 2. Ativar "Efeitos reduzidos". 3. Simular ausencia de `backdrop-filter` no DevTools. | Rolagem permanece fluida; "Efeitos reduzidos" e fallback sem `backdrop-filter` removem blur preservando bordas e contraste. | - | NaoExecutado | - | - |

---

## 12. Seguranca

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| SEG-01 | Seguranca | Tentar acessar dados de outro usuario (IDOR/BOLA) | Critica | API | Dois usuarios (A e B) com tokens validos | ID de tarefa/anotacao/anexo do usuario A chamado com JWT do usuario B | 1. Chamar `GET/PUT/DELETE /api/v1/tarefas/{idDeA}` com token de B. 2. Tentar `GET /api/v1/anexos/{idDeA}/download` com token de B. | API retorna 404 (sem vazar existencia nem dados do usuario A). | - | NaoExecutado | - | - |
| SEG-02 | Seguranca | Validar entrada invalida, CORS e Rate Limiting | Alta | API / Web | API em execucao | Payloads invalidos; origem nao autorizada; > 10 req/min em `/autenticacao/login` | 1. Enviar payload invalido e confirmar `ProblemDetails` 400 sem stack trace. 2. Testar requisicao de origem fora de `Cors:OrigensPermitidas`. 3. Disparar 12 logins em 1 minuto. | 400 higienizado com `correlationId`; CORS bloqueia origem nao listada; rate limit retorna 429 `ProblemDetails`. | - | NaoExecutado | - | - |
| SEG-03 | Seguranca | Auditoria de tokens em logs, localStorage e segredos no Git | Critica | Web / Android / Repositorio | Fluxo completo executado | DevTools Application, logs da API, `git status` / codigo | 1. Inspecionar `localStorage` no navegador. 2. Inspecionar console/logs Serilog durante login, refresh e edicao de anotacoes. 3. Revisar repositorio por senhas/keys. | Zero tokens/dados em `localStorage`; zero senhas/tokens/conteudo de notas nos logs; zero segredos versionados no Git. | - | NaoExecutado | - | - |
| SEG-04 | Seguranca | Verificar SQL parametrizado | Alta | Backend | Revisao do codigo `Kairo.Core` | Repositorios EF Core e `KairoDbContext` | 1. Inspecionar consultas em `Kairo.Core/Repositorios/EfCore/` e `KairoDbContext.cs`. | Nenhuma concatenacao de entrada externa em SQL; 100% EF Core parametrizado (apenas chamada estatica `nextval('kairo_sequencia_alteracao')`). | - | NaoExecutado | - | - |

---

## 13. Desempenho

| Id | Modulo | Funcionalidade | Prioridade | Plataforma | Pre-condicoes | Dados utilizados | Passos | Resultado esperado | Resultado obtido | Situacao | Evidencias | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| DES-01 | Desempenho | Lista grande, paginacao e rolagem | Media | Web / Android | 100+ tarefas cadastradas no espaco | `GET /api/v1/tarefas?pagina=1&tamanhoPagina=20` e lista local | 1. Consultar endpoint paginado e confirmar limite maximo de 100 itens. 2. Rolar lista e abrir modais no Android comparando Tema Padrao vs Tema Glass. | Paginacao respeita limites; rolagem e abertura de modais permanecem responsivas em ambos os temas. | - | NaoExecutado | - | - |
| DES-02 | Desempenho | Sincronizacao em lote | Media | Web / Android | 60 operacoes pendentes criadas offline | 60 tarefas criadas offline | 1. Reconectar e acompanhar aba Network durante o push. | Push dividido automaticamente em lotes de no maximo 50 operacoes + 10 operacoes, sem travar a interface. | - | NaoExecutado | - | - |
| DES-03 | Desempenho | Tamanho do build e comportamento apos inatividade da API (cold start Render) | Media | Vercel + Render | API em plano gratuito apos periodo de inatividade | Requisicao inicial apos hibernacao | 1. Abrir app Web/Android com API hibernando. 2. Observar exibicao imediata dos dados locais e sincronizacao apos a API acordar. | App exibe dados locais imediatamente, mostra status "Sincronizando..." sem erro fatal e conclui sincronizacao ao acordar a API. | - | NaoExecutado | - | - |
