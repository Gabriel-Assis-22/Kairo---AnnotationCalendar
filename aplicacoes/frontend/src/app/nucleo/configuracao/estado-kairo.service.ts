import { Injectable, computed, inject, signal } from '@angular/core';
import { environment } from '../../../environments/environment';
import {
  Anexo,
  Anotacao,
  CanalLembrete,
  Coluna,
  Compromisso,
  EspacoDeTrabalho,
  EstiloDeSuperficie,
  Etiqueta,
  Lembrete,
  OperacaoDeSincronizacao,
  PaletaId,
  PreferenciaVisual,
  PrioridadeTarefa,
  Quadro,
  SituacaoTarefa,
  Tarefa,
  TemaVisual,
  TipoAlvoAnexo,
  TipoAlvoLembrete,
  TipoEntidadeSincronizacao,
  TipoOperacaoSincronizacao
} from '../../compartilhado/modelos/modelos-dominio';
import { agoraIso, gerarUuid } from '../../compartilhado/utilitarios/utilitarios';
import { ApiRemotaService } from '../../dados/remoto/api-remota.service';
import {
  REPOSITORIO_ANEXOS,
  REPOSITORIO_ANOTACOES,
  REPOSITORIO_COMPROMISSOS,
  REPOSITORIO_ESPACOS,
  REPOSITORIO_ETIQUETAS,
  REPOSITORIO_FILA_SYNC,
  REPOSITORIO_LEMBRETES,
  REPOSITORIO_PREFERENCIAS,
  REPOSITORIO_QUADROS,
  REPOSITORIO_TAREFAS
} from '../../dados/repositorios/repositorios-contratos';
import { ServicoDePlataforma } from '../plataforma/servico-de-plataforma';
import { SincronizacaoService } from '../sincronizacao/sincronizacao.service';
import { TemaService } from './tema.service';

@Injectable({ providedIn: 'root' })
export class EstadoKairoService {
  private readonly _plataforma = inject(ServicoDePlataforma);
  private readonly _sync = inject(SincronizacaoService);
  private readonly _tema = inject(TemaService);
  private readonly _api = inject(ApiRemotaService);

  private readonly _repoEspacos = inject(REPOSITORIO_ESPACOS);
  private readonly _repoQuadros = inject(REPOSITORIO_QUADROS);
  private readonly _repoEtiquetas = inject(REPOSITORIO_ETIQUETAS);
  private readonly _repoTarefas = inject(REPOSITORIO_TAREFAS);
  private readonly _repoCompromissos = inject(REPOSITORIO_COMPROMISSOS);
  private readonly _repoAnotacoes = inject(REPOSITORIO_ANOTACOES);
  private readonly _repoLembretes = inject(REPOSITORIO_LEMBRETES);
  private readonly _repoAnexos = inject(REPOSITORIO_ANEXOS);
  private readonly _repoPreferencias = inject(REPOSITORIO_PREFERENCIAS);
  private readonly _repoFila = inject(REPOSITORIO_FILA_SYNC);

  readonly carregado = signal<boolean>(false);
  readonly espacoAtivoId = signal<string | null>(null);

  readonly espacos = signal<EspacoDeTrabalho[]>([]);
  readonly quadros = signal<Quadro[]>([]);
  readonly colunas = signal<Coluna[]>([]);
  readonly etiquetas = signal<Etiqueta[]>([]);
  readonly tarefas = signal<Tarefa[]>([]);
  readonly compromissos = signal<Compromisso[]>([]);
  readonly anotacoes = signal<Anotacao[]>([]);
  readonly lembretes = signal<Lembrete[]>([]);
  readonly anexos = signal<Anexo[]>([]);

  // Seletores filtrados pelo espaco de trabalho ativo e excluindo registros deletados logicamente
  readonly espacosAtivos = computed(() =>
    this.espacos()
      .filter((e) => !e.excluido)
      .sort((a, b) => Number(b.ehPadrao) - Number(a.ehPadrao) || a.nome.localeCompare(b.nome))
  );

  readonly espacoAtivo = computed<EspacoDeTrabalho | null>(() => {
    const id = this.espacoAtivoId();
    const lista = this.espacosAtivos();
    return lista.find((e) => e.id === id) ?? lista[0] ?? null;
  });

  readonly quadrosDoEspaco = computed(() => {
    const espacoId = this.espacoAtivo()?.id;
    const colunasAtivas = this.colunas().filter((c) => !c.excluida);
    return this.quadros()
      .filter((q) => !q.excluido && (!espacoId || q.espacoDeTrabalhoId === espacoId))
      .map((q) => ({
        ...q,
        colunas: colunasAtivas
          .filter((c) => c.quadroId === q.id)
          .sort((a, b) => a.posicao - b.posicao)
      }))
      .sort((a, b) => Number(b.ehPadrao) - Number(a.ehPadrao) || a.nome.localeCompare(b.nome));
  });

  readonly etiquetasDoEspaco = computed(() => {
    const espacoId = this.espacoAtivo()?.id;
    return this.etiquetas()
      .filter((e) => !e.excluida && (!espacoId || e.espacoDeTrabalhoId === espacoId))
      .sort((a, b) => a.nome.localeCompare(b.nome));
  });

  readonly tarefasDoEspaco = computed(() => {
    const espacoId = this.espacoAtivo()?.id;
    return this.tarefas().filter((t) => !t.excluida && (!espacoId || t.espacoDeTrabalhoId === espacoId));
  });

  readonly compromissosDoEspaco = computed(() => {
    const espacoId = this.espacoAtivo()?.id;
    return this.compromissos()
      .filter((c) => !c.excluido && (!espacoId || c.espacoDeTrabalhoId === espacoId))
      .sort((a, b) => a.dataDeInicio.localeCompare(b.dataDeInicio));
  });

  readonly anotacoesDoEspaco = computed(() => {
    const espacoId = this.espacoAtivo()?.id;
    return this.anotacoes()
      .filter((a) => !a.excluida && (!espacoId || a.espacoDeTrabalhoId === espacoId))
      .sort((a, b) => b.dataDeAtualizacao.localeCompare(a.dataDeAtualizacao));
  });

  readonly lembretesDoEspaco = computed(() => {
    const espacoId = this.espacoAtivo()?.id;
    return this.lembretes()
      .filter((l) => !l.excluido && (!espacoId || l.espacoDeTrabalhoId === espacoId))
      .sort((a, b) => a.dataHoraDisparo.localeCompare(b.dataHoraDisparo));
  });

  readonly lembretesVencidos = computed(() => {
    const agoraMs = Date.now();
    return this.lembretesDoEspaco().filter(
      (l) => l.ativo && !l.disparado && new Date(l.dataHoraDisparo).getTime() <= agoraMs
    );
  });

  async inicializarAposLoginAsync(): Promise<void> {
    this._sync.registrarCallbackAposSincronizar(() => this.carregarDadosLocaisAsync());
    this._plataforma.aoReconectar(() => void this._sync.sincronizarAgoraAsync(false));
    this._plataforma.aoVoltarPrimeiroPlano(() => void this._sync.sincronizarAgoraAsync(false));

    await this.carregarDadosLocaisAsync();
    await this._sync.atualizarContagemFilaAsync();

    // No primeiro acesso (banco local ainda sem espacos do servidor), aguarda o primeiro pull
    // para carregar o espaco padrao real do PostgreSQL antes de permitir criacoes.
    if (this.espacosAtivos().length === 0 && this._plataforma.estaOnline()) {
      await this._sync.sincronizarAgoraAsync(false);
    } else {
      void this._sync.sincronizarAgoraAsync(false);
    }

    this._sync.iniciarSincronizacaoPeriodica(environment.intervaloSyncAutomaticoMs);
  }

  async carregarDadosLocaisAsync(): Promise<void> {
    const [
      espacos,
      quadros,
      colunas,
      etiquetas,
      tarefas,
      compromissos,
      anotacoes,
      lembretes,
      anexos,
      preferencia
    ] = await Promise.all([
      this._repoEspacos.listar(),
      this._repoQuadros.listarQuadros(),
      this._repoQuadros.listarColunas(),
      this._repoEtiquetas.listar(),
      this._repoTarefas.listar(),
      this._repoCompromissos.listar(),
      this._repoAnotacoes.listar(),
      this._repoLembretes.listar(),
      this._repoAnexos.listar(),
      this._repoPreferencias.obter()
    ]);

    // Auto-migracao: remove espacos padrao fantasmas (criados localmente com sequencia 0 antes do primeiro pull)
    // e reaponta registros/operacoes pendentes para o espaco padrao real vindo do servidor.
    const espacoRealServidor = espacos.find((e) => !e.excluido && e.ehPadrao && e.sequenciaDeAlteracao > 0);
    const fantasmas = espacos.filter((e) => !e.excluido && e.ehPadrao && e.sequenciaDeAlteracao === 0);

    let reenviarAposMigracao = false;
    if (espacoRealServidor && fantasmas.length > 0) {
      const idsFantasmas = new Set(fantasmas.map((f) => f.id));

      for (const fantasma of fantasmas) {
        fantasma.excluido = true;
        fantasma.dataDeExclusao = agoraIso();
        await this._repoEspacos.salvar(fantasma);
      }

      for (const t of tarefas) {
        if (idsFantasmas.has(t.espacoDeTrabalhoId)) {
          t.espacoDeTrabalhoId = espacoRealServidor.id;
          await this._repoTarefas.salvar(t);
        }
      }
      for (const c of compromissos) {
        if (idsFantasmas.has(c.espacoDeTrabalhoId)) {
          c.espacoDeTrabalhoId = espacoRealServidor.id;
          await this._repoCompromissos.salvar(c);
        }
      }
      for (const a of anotacoes) {
        if (idsFantasmas.has(a.espacoDeTrabalhoId)) {
          a.espacoDeTrabalhoId = espacoRealServidor.id;
          await this._repoAnotacoes.salvar(a);
        }
      }
      for (const l of lembretes) {
        if (idsFantasmas.has(l.espacoDeTrabalhoId)) {
          l.espacoDeTrabalhoId = espacoRealServidor.id;
          await this._repoLembretes.salvar(l);
        }
      }
      for (const et of etiquetas) {
        if (idsFantasmas.has(et.espacoDeTrabalhoId)) {
          et.espacoDeTrabalhoId = espacoRealServidor.id;
          await this._repoEtiquetas.salvar(et);
        }
      }
      for (const q of quadros) {
        if (idsFantasmas.has(q.espacoDeTrabalhoId)) {
          q.espacoDeTrabalhoId = espacoRealServidor.id;
          await this._repoQuadros.salvarQuadro(q);
        }
      }

      const fila = await this._repoFila.listarTodas();
      for (const op of fila) {
        const payload = op.payload as Record<string, unknown> | null;
        if (payload && typeof payload['espacoDeTrabalhoId'] === 'string' && idsFantasmas.has(payload['espacoDeTrabalhoId'])) {
          payload['espacoDeTrabalhoId'] = espacoRealServidor.id;
          op.estado = 'Pendente';
          op.tentativas = 0;
          op.ultimoErro = null;
          op.proximaTentativaEm = null;
          await this._repoFila.salvar(op);
          reenviarAposMigracao = true;
        }
      }

      const salvoAnterior = await this._plataforma.obterEspacoAtivoIdAsync();
      if (salvoAnterior && idsFantasmas.has(salvoAnterior)) {
        await this._plataforma.salvarEspacoAtivoIdAsync(espacoRealServidor.id);
      }
    }

    // Extrai colunas embutidas vindas de quadros caso ainda nao estejam na tabela de colunas
    const mapaColunas = new Map<string, Coluna>();
    for (const c of colunas) mapaColunas.set(c.id, c);
    for (const q of quadros) {
      for (const c of q.colunas ?? []) {
        if (!mapaColunas.has(c.id)) mapaColunas.set(c.id, c);
      }
    }

    this.espacos.set(espacos);
    this.quadros.set(quadros);
    this.colunas.set(Array.from(mapaColunas.values()));
    this.etiquetas.set(etiquetas);
    this.tarefas.set(tarefas);
    this.compromissos.set(compromissos);
    this.anotacoes.set(anotacoes);
    this.lembretes.set(lembretes);
    this.anexos.set(anexos);

    if (preferencia) {
      this._tema.aplicarPreferencia(preferencia);
    }

    const salvoId = await this._plataforma.obterEspacoAtivoIdAsync();
    const ativos = espacos.filter((e) => !e.excluido);
    const selecionado =
      ativos.find((e) => e.id === salvoId) ??
      ativos.find((e) => e.ehPadrao && e.sequenciaDeAlteracao > 0) ??
      ativos.find((e) => e.ehPadrao) ??
      ativos[0] ??
      null;
    this.espacoAtivoId.set(selecionado?.id ?? null);

    this.carregado.set(true);

    if (reenviarAposMigracao) {
      await this._sync.atualizarContagemFilaAsync();
      this._sync.agendarSincronizacaoComDebounce(400);
    }
  }

  limparEstadoEmMemoria(): void {
    this._sync.pararSincronizacaoPeriodica();
    this.espacos.set([]);
    this.quadros.set([]);
    this.colunas.set([]);
    this.etiquetas.set([]);
    this.tarefas.set([]);
    this.compromissos.set([]);
    this.anotacoes.set([]);
    this.lembretes.set([]);
    this.anexos.set([]);
    this.espacoAtivoId.set(null);
    this.carregado.set(false);
  }

  async selecionarEspacoAsync(espacoId: string): Promise<void> {
    this.espacoAtivoId.set(espacoId);
    await this._plataforma.salvarEspacoAtivoIdAsync(espacoId);
  }

  // ==================== ESPACOS DE TRABALHO ====================

  async criarEspacoAsync(nome: string, descricao: string | null, cor: string): Promise<EspacoDeTrabalho> {
    const agora = agoraIso();
    const novo: EspacoDeTrabalho = {
      id: gerarUuid(),
      nome: nome.trim(),
      descricao: descricao?.trim() || null,
      cor: cor || '#2563EB',
      icone: 'folder-outline',
      ehPadrao: false,
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluido: false
    };

    await this._repoEspacos.salvar(novo);
    this.espacos.update((lista) => [...lista, novo]);
    await this.enfileirarAsync('EspacoDeTrabalho', novo.id, 'Criar', 0, {
      nome: novo.nome,
      descricao: novo.descricao,
      cor: novo.cor,
      icone: novo.icone
    });
    return novo;
  }

  async excluirEspacoAsync(id: string): Promise<void> {
    const atual = this.espacos().find((e) => e.id === id);
    if (!atual || atual.ehPadrao) return;

    const agora = agoraIso();
    const atualizado: EspacoDeTrabalho = {
      ...atual,
      excluido: true,
      dataDeExclusao: agora,
      dataDeAtualizacao: agora,
      versao: atual.versao + 1
    };

    await this._repoEspacos.salvar(atualizado);
    this.espacos.update((lista) => lista.map((e) => (e.id === id ? atualizado : e)));
    if (this.espacoAtivoId() === id) {
      const padrao = this.espacosAtivos()[0];
      if (padrao) await this.selecionarEspacoAsync(padrao.id);
    }
    await this.enfileirarAsync('EspacoDeTrabalho', id, 'Excluir', atual.versao, null);
  }

  // ==================== TAREFAS ====================

  async criarTarefaAsync(dados: {
    titulo: string;
    descricao?: string | null;
    dataDePrazo?: string | null;
    prazoTemHorario?: boolean;
    prioridade: PrioridadeTarefa;
    quadroId?: string | null;
    colunaId?: string | null;
    etiquetasIds?: string[];
  }): Promise<Tarefa> {
    const espacoId = this.espacoAtivo()!.id;
    const quadroPadrao = this.quadrosDoEspaco()[0];
    const quadroId = dados.quadroId ?? quadroPadrao?.id ?? null;
    const colunaId = dados.colunaId ?? quadroPadrao?.colunas[0]?.id ?? null;
    const agora = agoraIso();

    const nova: Tarefa = {
      id: gerarUuid(),
      espacoDeTrabalhoId: espacoId,
      titulo: dados.titulo.trim(),
      descricao: dados.descricao?.trim() || null,
      dataDeInicio: null,
      dataDePrazo: dados.dataDePrazo || null,
      prazoTemHorario: Boolean(dados.dataDePrazo && dados.prazoTemHorario),
      prioridade: dados.prioridade,
      situacao: 'Pendente',
      dataDeConclusao: null,
      quadroId,
      colunaId,
      posicao: this.tarefasDoEspaco().filter((t) => t.colunaId === colunaId).length,
      etiquetasIds: dados.etiquetasIds ?? [],
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluida: false
    };

    await this._repoTarefas.salvar(nova);
    this.tarefas.update((lista) => [nova, ...lista]);
    await this.enfileirarAsync('Tarefa', nova.id, 'Criar', 0, this.payloadTarefa(nova));
    return nova;
  }

  async atualizarTarefaAsync(
    tarefa: Tarefa,
    alteracoes: Partial<Tarefa>,
    camposAlterados?: string[]
  ): Promise<Tarefa> {
    const agora = agoraIso();
    const atualizada: Tarefa = {
      ...tarefa,
      ...alteracoes,
      dataDeAtualizacao: agora,
      versao: tarefa.versao + 1
    };

    await this._repoTarefas.salvar(atualizada);
    this.tarefas.update((lista) => lista.map((t) => (t.id === tarefa.id ? atualizada : t)));
    await this.enfileirarAsync('Tarefa', tarefa.id, 'Atualizar', tarefa.versao, this.payloadTarefa(atualizada), camposAlterados);
    return atualizada;
  }

  async alternarConclusaoTarefaAsync(tarefa: Tarefa): Promise<void> {
    const concluir = tarefa.situacao !== 'Concluida';
    const quadro = this.quadrosDoEspaco().find((q) => q.id === tarefa.quadroId);
    let novaColunaId = tarefa.colunaId;

    if (quadro) {
      if (concluir) {
        const colConclusao = quadro.colunas.find((c) => c.ehColunaDeConclusao);
        if (colConclusao) novaColunaId = colConclusao.id;
      } else {
        const colInicial = quadro.colunas.find((c) => !c.ehColunaDeConclusao);
        if (colInicial) novaColunaId = colInicial.id;
      }
    }

    const novaSituacao: SituacaoTarefa = concluir ? 'Concluida' : 'Pendente';
    await this.atualizarTarefaAsync(
      tarefa,
      {
        situacao: novaSituacao,
        dataDeConclusao: concluir ? agoraIso() : null,
        colunaId: novaColunaId
      },
      ['situacao', 'colunaId']
    );
  }

  async moverTarefaNoQuadroAsync(tarefa: Tarefa, quadroId: string, colunaDestino: Coluna, novaPosicao: number): Promise<void> {
    const novaSituacao: SituacaoTarefa = colunaDestino.ehColunaDeConclusao
      ? 'Concluida'
      : tarefa.situacao === 'Concluida'
        ? 'EmAndamento'
        : tarefa.situacao;

    await this.atualizarTarefaAsync(
      tarefa,
      {
        quadroId,
        colunaId: colunaDestino.id,
        posicao: Math.max(0, novaPosicao),
        situacao: novaSituacao,
        dataDeConclusao: novaSituacao === 'Concluida' ? tarefa.dataDeConclusao ?? agoraIso() : null
      },
      ['quadroId', 'colunaId', 'posicao', 'situacao']
    );
  }

  async excluirTarefaAsync(tarefa: Tarefa): Promise<void> {
    const agora = agoraIso();
    const excluida: Tarefa = {
      ...tarefa,
      excluida: true,
      dataDeExclusao: agora,
      dataDeAtualizacao: agora,
      versao: tarefa.versao + 1
    };
    await this._repoTarefas.salvar(excluida);
    this.tarefas.update((lista) => lista.map((t) => (t.id === tarefa.id ? excluida : t)));
    await this.enfileirarAsync('Tarefa', tarefa.id, 'Excluir', tarefa.versao, null);
  }

  // ==================== ETIQUETAS ====================

  async criarEtiquetaAsync(nome: string, cor: string): Promise<Etiqueta> {
    const espacoId = this.espacoAtivo()!.id;
    const agora = agoraIso();
    const nova: Etiqueta = {
      id: gerarUuid(),
      espacoDeTrabalhoId: espacoId,
      nome: nome.trim(),
      cor: cor || '#0F766E',
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluida: false
    };

    await this._repoEtiquetas.salvar(nova);
    this.etiquetas.update((lista) => [...lista, nova]);
    await this.enfileirarAsync('Etiqueta', nova.id, 'Criar', 0, {
      espacoDeTrabalhoId: nova.espacoDeTrabalhoId,
      nome: nova.nome,
      cor: nova.cor
    });
    return nova;
  }

  async excluirEtiquetaAsync(etiqueta: Etiqueta): Promise<void> {
    const agora = agoraIso();
    const excluida: Etiqueta = {
      ...etiqueta,
      excluida: true,
      dataDeExclusao: agora,
      dataDeAtualizacao: agora,
      versao: etiqueta.versao + 1
    };
    await this._repoEtiquetas.salvar(excluida);
    this.etiquetas.update((lista) => lista.map((e) => (e.id === etiqueta.id ? excluida : e)));
    await this.enfileirarAsync('Etiqueta', etiqueta.id, 'Excluir', etiqueta.versao, null);
  }

  // ==================== QUADROS E COLUNAS ====================

  async criarQuadroAsync(nome: string, descricao?: string | null): Promise<Quadro> {
    const espacoId = this.espacoAtivo()!.id;
    const agora = agoraIso();
    const quadroId = gerarUuid();

    const colunasIniciais: Coluna[] = [
      { id: gerarUuid(), quadroId, nome: 'A Fazer', posicao: 0, ehColunaDeConclusao: false, dataDeCriacao: agora, dataDeAtualizacao: agora, versao: 1, sequenciaDeAlteracao: 0, excluida: false },
      { id: gerarUuid(), quadroId, nome: 'Em Andamento', posicao: 1, ehColunaDeConclusao: false, dataDeCriacao: agora, dataDeAtualizacao: agora, versao: 1, sequenciaDeAlteracao: 0, excluida: false },
      { id: gerarUuid(), quadroId, nome: 'Concluido', posicao: 2, ehColunaDeConclusao: true, dataDeCriacao: agora, dataDeAtualizacao: agora, versao: 1, sequenciaDeAlteracao: 0, excluida: false }
    ];

    const novo: Quadro = {
      id: quadroId,
      espacoDeTrabalhoId: espacoId,
      nome: nome.trim(),
      descricao: descricao?.trim() || null,
      ehPadrao: false,
      colunas: colunasIniciais,
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluido: false
    };

    await this._repoQuadros.salvarQuadro(novo);
    await this._repoQuadros.salvarColunasLote(colunasIniciais);
    this.quadros.update((lista) => [...lista, novo]);
    this.colunas.update((lista) => [...lista, ...colunasIniciais]);

    await this.enfileirarAsync('Quadro', novo.id, 'Criar', 0, {
      espacoDeTrabalhoId: novo.espacoDeTrabalhoId,
      nome: novo.nome,
      descricao: novo.descricao
    });

    for (const col of colunasIniciais) {
      await this.enfileirarAsync('Coluna', col.id, 'Criar', 0, {
        quadroId: col.quadroId,
        nome: col.nome,
        posicao: col.posicao,
        ehColunaDeConclusao: col.ehColunaDeConclusao
      });
    }

    return novo;
  }

  async adicionarColunaAsync(quadroId: string, nome: string, ehColunaDeConclusao: boolean): Promise<Coluna> {
    const agora = agoraIso();
    const existentes = this.colunas().filter((c) => c.quadroId === quadroId && !c.excluida);
    const nova: Coluna = {
      id: gerarUuid(),
      quadroId,
      nome: nome.trim(),
      posicao: existentes.length,
      ehColunaDeConclusao,
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluida: false
    };

    await this._repoQuadros.salvarColuna(nova);
    this.colunas.update((lista) => [...lista, nova]);
    await this.enfileirarAsync('Coluna', nova.id, 'Criar', 0, {
      quadroId: nova.quadroId,
      nome: nova.nome,
      posicao: nova.posicao,
      ehColunaDeConclusao: nova.ehColunaDeConclusao
    });
    return nova;
  }

  // ==================== COMPROMISSOS ====================

  async criarCompromissoAsync(dados: {
    titulo: string;
    descricao?: string | null;
    dataDeInicio: string;
    dataDeFim: string;
    diaInteiro: boolean;
    local?: string | null;
  }): Promise<Compromisso> {
    const espacoId = this.espacoAtivo()!.id;
    const agora = agoraIso();
    const novo: Compromisso = {
      id: gerarUuid(),
      espacoDeTrabalhoId: espacoId,
      titulo: dados.titulo.trim(),
      descricao: dados.descricao?.trim() || null,
      dataDeInicio: dados.dataDeInicio,
      dataDeFim: dados.dataDeFim,
      diaInteiro: dados.diaInteiro,
      local: dados.local?.trim() || null,
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluido: false
    };

    await this._repoCompromissos.salvar(novo);
    this.compromissos.update((lista) => [...lista, novo]);
    await this.enfileirarAsync('Compromisso', novo.id, 'Criar', 0, {
      espacoDeTrabalhoId: novo.espacoDeTrabalhoId,
      titulo: novo.titulo,
      descricao: novo.descricao,
      dataDeInicio: novo.dataDeInicio,
      dataDeFim: novo.dataDeFim,
      diaInteiro: novo.diaInteiro,
      local: novo.local
    });
    return novo;
  }

  async atualizarCompromissoAsync(compromisso: Compromisso, alteracoes: Partial<Compromisso>): Promise<Compromisso> {
    const agora = agoraIso();
    const atualizado: Compromisso = {
      ...compromisso,
      ...alteracoes,
      dataDeAtualizacao: agora,
      versao: compromisso.versao + 1
    };

    await this._repoCompromissos.salvar(atualizado);
    this.compromissos.update((lista) => lista.map((c) => (c.id === compromisso.id ? atualizado : c)));
    await this.enfileirarAsync('Compromisso', compromisso.id, 'Atualizar', compromisso.versao, {
      espacoDeTrabalhoId: atualizado.espacoDeTrabalhoId,
      titulo: atualizado.titulo,
      descricao: atualizado.descricao,
      dataDeInicio: atualizado.dataDeInicio,
      dataDeFim: atualizado.dataDeFim,
      diaInteiro: atualizado.diaInteiro,
      local: atualizado.local
    });
    return atualizado;
  }

  async excluirCompromissoAsync(compromisso: Compromisso): Promise<void> {
    const agora = agoraIso();
    const excluido: Compromisso = {
      ...compromisso,
      excluido: true,
      dataDeExclusao: agora,
      dataDeAtualizacao: agora,
      versao: compromisso.versao + 1
    };

    await this._repoCompromissos.salvar(excluido);
    this.compromissos.update((lista) => lista.map((c) => (c.id === compromisso.id ? excluido : c)));
    await this.enfileirarAsync('Compromisso', compromisso.id, 'Excluir', compromisso.versao, null);
  }

  // ==================== ANOTACOES ====================

  async criarAnotacaoAsync(titulo: string, conteudo: string): Promise<Anotacao> {
    const espacoId = this.espacoAtivo()!.id;
    const agora = agoraIso();
    const nova: Anotacao = {
      id: gerarUuid(),
      espacoDeTrabalhoId: espacoId,
      titulo: titulo.trim(),
      conteudo,
      ehCopiaDeConflito: false,
      anotacaoOrigemId: null,
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluida: false
    };

    await this._repoAnotacoes.salvar(nova);
    this.anotacoes.update((lista) => [nova, ...lista]);
    await this.enfileirarAsync('Anotacao', nova.id, 'Criar', 0, {
      espacoDeTrabalhoId: nova.espacoDeTrabalhoId,
      titulo: nova.titulo,
      conteudo: nova.conteudo
    });
    return nova;
  }

  async atualizarAnotacaoAsync(anotacao: Anotacao, titulo: string, conteudo: string): Promise<Anotacao> {
    const agora = agoraIso();
    const atualizada: Anotacao = {
      ...anotacao,
      titulo: titulo.trim(),
      conteudo,
      dataDeAtualizacao: agora,
      versao: anotacao.versao + 1
    };

    await this._repoAnotacoes.salvar(atualizada);
    this.anotacoes.update((lista) => lista.map((a) => (a.id === anotacao.id ? atualizada : a)));
    await this.enfileirarAsync('Anotacao', anotacao.id, 'Atualizar', anotacao.versao, {
      espacoDeTrabalhoId: atualizada.espacoDeTrabalhoId,
      titulo: atualizada.titulo,
      conteudo: atualizada.conteudo
    });
    return atualizada;
  }

  async excluirAnotacaoAsync(anotacao: Anotacao): Promise<void> {
    const agora = agoraIso();
    const excluida: Anotacao = {
      ...anotacao,
      excluida: true,
      dataDeExclusao: agora,
      dataDeAtualizacao: agora,
      versao: anotacao.versao + 1
    };

    await this._repoAnotacoes.salvar(excluida);
    this.anotacoes.update((lista) => lista.map((a) => (a.id === anotacao.id ? excluida : a)));
    await this.enfileirarAsync('Anotacao', anotacao.id, 'Excluir', anotacao.versao, null);
  }

  // ==================== LEMBRETES ====================

  async criarLembreteAsync(dados: {
    tipoAlvo: TipoAlvoLembrete;
    alvoId?: string | null;
    titulo: string;
    dataHoraDisparo: string;
    canal: CanalLembrete;
  }): Promise<Lembrete> {
    const espacoId = this.espacoAtivo()!.id;
    const agora = agoraIso();
    const novo: Lembrete = {
      id: gerarUuid(),
      espacoDeTrabalhoId: espacoId,
      tipoAlvo: dados.tipoAlvo,
      alvoId: dados.tipoAlvo === 'Avulso' ? null : (dados.alvoId ?? null),
      titulo: dados.titulo.trim(),
      dataHoraDisparo: dados.dataHoraDisparo,
      canal: dados.canal,
      ativo: true,
      disparado: false,
      dataDeDisparo: null,
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluido: false
    };

    await this._repoLembretes.salvar(novo);
    this.lembretes.update((lista) => [...lista, novo]);
    await this._plataforma.agendarNotificacaoLembreteAsync(novo);
    await this.enfileirarAsync('Lembrete', novo.id, 'Criar', 0, {
      espacoDeTrabalhoId: novo.espacoDeTrabalhoId,
      tipoAlvo: novo.tipoAlvo,
      alvoId: novo.alvoId,
      titulo: novo.titulo,
      dataHoraDisparo: novo.dataHoraDisparo,
      canal: novo.canal,
      ativo: novo.ativo,
      disparado: novo.disparado
    });
    return novo;
  }

  async marcarLembreteDisparadoAsync(lembrete: Lembrete): Promise<void> {
    const agora = agoraIso();
    const atualizado: Lembrete = {
      ...lembrete,
      disparado: true,
      dataDeDisparo: agora,
      dataDeAtualizacao: agora,
      versao: lembrete.versao + 1
    };

    await this._repoLembretes.salvar(atualizado);
    this.lembretes.update((lista) => lista.map((l) => (l.id === lembrete.id ? atualizado : l)));
    await this._plataforma.cancelarNotificacaoLembreteAsync(lembrete.id);
    await this.enfileirarAsync('Lembrete', lembrete.id, 'Atualizar', lembrete.versao, {
      espacoDeTrabalhoId: atualizado.espacoDeTrabalhoId,
      tipoAlvo: atualizado.tipoAlvo,
      alvoId: atualizado.alvoId,
      titulo: atualizado.titulo,
      dataHoraDisparo: atualizado.dataHoraDisparo,
      canal: atualizado.canal,
      ativo: atualizado.ativo,
      disparado: atualizado.disparado
    });
  }

  async excluirLembreteAsync(lembrete: Lembrete): Promise<void> {
    const agora = agoraIso();
    const excluido: Lembrete = {
      ...lembrete,
      excluido: true,
      ativo: false,
      dataDeExclusao: agora,
      dataDeAtualizacao: agora,
      versao: lembrete.versao + 1
    };

    await this._repoLembretes.salvar(excluido);
    this.lembretes.update((lista) => lista.map((l) => (l.id === lembrete.id ? excluido : l)));
    await this._plataforma.cancelarNotificacaoLembreteAsync(lembrete.id);
    await this.enfileirarAsync('Lembrete', lembrete.id, 'Excluir', lembrete.versao, null);
  }

  // ==================== ANEXOS ====================

  obterAnexosDoAlvo(tipoAlvo: TipoAlvoAnexo, alvoId: string): Anexo[] {
    return this.anexos().filter((a) => !a.excluido && a.tipoAlvo === tipoAlvo && a.alvoId === alvoId);
  }

  async adicionarAnexoAsync(tipoAlvo: TipoAlvoAnexo, alvoId: string, arquivo: File): Promise<Anexo> {
    if (arquivo.size > 5 * 1024 * 1024) {
      throw new Error('O arquivo excede o limite de 5 MB.');
    }

    const espacoId = this.espacoAtivo()!.id;
    const id = gerarUuid();
    const agora = agoraIso();
    const base64 = await this.arquivoParaBase64Async(arquivo);

    const anexoLocal: Anexo = {
      id,
      espacoDeTrabalhoId: espacoId,
      tipoAlvo,
      alvoId,
      nomeOriginal: arquivo.name,
      tipoConteudo: arquivo.type || 'application/octet-stream',
      tamanhoEmBytes: arquivo.size,
      hashSha256: '',
      dataDeCriacao: agora,
      dataDeAtualizacao: agora,
      versao: 1,
      sequenciaDeAlteracao: 0,
      excluido: false,
      pendenteEnvio: true
    };

    await this._repoAnexos.salvar(anexoLocal);
    await this._repoAnexos.salvarBinario({
      id,
      nomeOriginal: arquivo.name,
      tipoConteudo: anexoLocal.tipoConteudo,
      base64
    });

    this.anexos.update((lista) => [anexoLocal, ...lista]);
    this._sync.agendarSincronizacaoComDebounce(500);
    return anexoLocal;
  }

  async baixarAnexoAsync(anexo: Anexo): Promise<void> {
    const local = await this._repoAnexos.obterBinario(anexo.id);
    let blob: Blob;

    if (local) {
      const bytes = Uint8Array.from(atob(local.base64), (c) => c.charCodeAt(0));
      blob = new Blob([bytes], { type: local.tipoConteudo });
    } else {
      blob = await this._api.baixarAnexoAsync(anexo.id);
    }

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = anexo.nomeOriginal;
    link.click();
    setTimeout(() => URL.revokeObjectURL(url), 5000);
  }

  async excluirAnexoAsync(anexo: Anexo): Promise<void> {
    const agora = agoraIso();
    const excluido: Anexo = {
      ...anexo,
      excluido: true,
      dataDeExclusao: agora,
      dataDeAtualizacao: agora,
      versao: anexo.versao + 1
    };

    await this._repoAnexos.salvar(excluido);
    await this._repoAnexos.removerBinario(anexo.id);
    this.anexos.update((lista) => lista.map((a) => (a.id === anexo.id ? excluido : a)));
    if (!anexo.pendenteEnvio) {
      await this.enfileirarAsync('Anexo', anexo.id, 'Excluir', anexo.versao, null);
    }
  }

  // ==================== PREFERENCIAS VISUAIS ====================

  async atualizarPreferenciasVisuaisAsync(alteracoes: {
    tema?: TemaVisual;
    estiloDeSuperficie?: EstiloDeSuperficie;
    paletaId?: PaletaId;
    efeitosReduzidos?: boolean;
  }): Promise<void> {
    const atual = this._tema.preferencia();
    const nova: PreferenciaVisual = {
      ...atual,
      ...alteracoes,
      id: atual.id === 'local-padrao' ? gerarUuid() : atual.id,
      dataDeAtualizacao: agoraIso(),
      versao: atual.versao + 1
    };

    this._tema.aplicarPreferencia(nova);
    await this._repoPreferencias.salvar(nova);
    await this.enfileirarAsync('PreferenciaVisual', nova.id, 'Atualizar', atual.versao, {
      tema: nova.tema,
      estiloDeSuperficie: nova.estiloDeSuperficie,
      paletaId: nova.paletaId,
      efeitosReduzidos: nova.efeitosReduzidos
    });
  }

  private payloadTarefa(t: Tarefa) {
    return {
      espacoDeTrabalhoId: t.espacoDeTrabalhoId,
      titulo: t.titulo,
      descricao: t.descricao,
      dataDeInicio: t.dataDeInicio,
      dataDePrazo: t.dataDePrazo,
      prazoTemHorario: t.prazoTemHorario,
      prioridade: t.prioridade,
      situacao: t.situacao,
      quadroId: t.quadroId,
      colunaId: t.colunaId,
      posicao: t.posicao,
      etiquetasIds: t.etiquetasIds
    };
  }

  private async enfileirarAsync(
    tipoEntidade: TipoEntidadeSincronizacao,
    entidadeId: string,
    tipoOperacao: TipoOperacaoSincronizacao,
    versaoEsperada: number,
    payload: unknown,
    camposAlterados?: string[]
  ): Promise<void> {
    const dispositivoId = await this._plataforma.obterDispositivoIdAsync();
    const operacao: OperacaoDeSincronizacao = {
      idOperacao: gerarUuid(),
      dispositivoId,
      entidadeId,
      tipoEntidade,
      tipoOperacao,
      versaoEsperada,
      dataLocal: agoraIso(),
      camposAlterados,
      payload,
      tentativas: 0,
      estado: 'Pendente',
      ultimoErro: null,
      proximaTentativaEm: null
    };

    await this._sync.enfileirarOperacaoAsync(operacao);
  }

  private arquivoParaBase64Async(arquivo: File): Promise<string> {
    return new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => {
        const res = String(reader.result ?? '');
        const idx = res.indexOf(',');
        resolve(idx >= 0 ? res.slice(idx + 1) : res);
      };
      reader.onerror = () => reject(reader.error ?? new Error('Falha ao ler arquivo local.'));
      reader.readAsDataURL(arquivo);
    });
  }
}
