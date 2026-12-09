import {
  Anexo,
  AnexoBinarioLocal,
  Anotacao,
  Coluna,
  Compromisso,
  EspacoDeTrabalho,
  Etiqueta,
  Lembrete,
  OperacaoDeSincronizacao,
  PreferenciaVisual,
  Quadro,
  SessaoLocal,
  Tarefa
} from '../../compartilhado/modelos/modelos-dominio';
import { BancoIndexedDb } from '../local/indexeddb/banco-indexeddb';
import {
  RepositorioDeAnexos,
  RepositorioDeAnotacoes,
  RepositorioDeCompromissos,
  RepositorioDeEspacos,
  RepositorioDeEtiquetas,
  RepositorioDeFilaDeSincronizacao,
  RepositorioDeLembretes,
  RepositorioDePreferencias,
  RepositorioDeQuadros,
  RepositorioDeSessaoLocal,
  RepositorioDeTarefas
} from './repositorios-contratos';

export class RepositorioDeEspacosIndexedDb implements RepositorioDeEspacos {
  constructor(private readonly _db: BancoIndexedDb) {}
  listar = () => this._db.listarAsync<EspacoDeTrabalho>('espacos');
  obterPorId = (id: string) => this._db.obterPorIdAsync<EspacoDeTrabalho>('espacos', id);
  salvar = (espaco: EspacoDeTrabalho) => this._db.salvarAsync('espacos', espaco);
  salvarLote = (espacos: EspacoDeTrabalho[]) => this._db.salvarEmLoteAsync('espacos', espacos);
}

export class RepositorioDeTarefasIndexedDb implements RepositorioDeTarefas {
  constructor(private readonly _db: BancoIndexedDb) {}
  listar = () => this._db.listarAsync<Tarefa>('tarefas');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Tarefa>('tarefas', id);
  salvar = (tarefa: Tarefa) => this._db.salvarAsync('tarefas', tarefa);
  salvarLote = (tarefas: Tarefa[]) => this._db.salvarEmLoteAsync('tarefas', tarefas);
}

export class RepositorioDeEtiquetasIndexedDb implements RepositorioDeEtiquetas {
  constructor(private readonly _db: BancoIndexedDb) {}
  listar = () => this._db.listarAsync<Etiqueta>('etiquetas');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Etiqueta>('etiquetas', id);
  salvar = (etiqueta: Etiqueta) => this._db.salvarAsync('etiquetas', etiqueta);
  salvarLote = (etiquetas: Etiqueta[]) => this._db.salvarEmLoteAsync('etiquetas', etiquetas);
}

export class RepositorioDeQuadrosIndexedDb implements RepositorioDeQuadros {
  constructor(private readonly _db: BancoIndexedDb) {}
  listarQuadros = () => this._db.listarAsync<Quadro>('quadros');
  listarColunas = () => this._db.listarAsync<Coluna>('colunas');
  salvarQuadro = (quadro: Quadro) => this._db.salvarAsync('quadros', quadro);
  salvarQuadrosLote = (quadros: Quadro[]) => this._db.salvarEmLoteAsync('quadros', quadros);
  salvarColuna = (coluna: Coluna) => this._db.salvarAsync('colunas', coluna);
  salvarColunasLote = (colunas: Coluna[]) => this._db.salvarEmLoteAsync('colunas', colunas);
}

export class RepositorioDeCompromissosIndexedDb implements RepositorioDeCompromissos {
  constructor(private readonly _db: BancoIndexedDb) {}
  listar = () => this._db.listarAsync<Compromisso>('compromissos');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Compromisso>('compromissos', id);
  salvar = (compromisso: Compromisso) => this._db.salvarAsync('compromissos', compromisso);
  salvarLote = (compromissos: Compromisso[]) => this._db.salvarEmLoteAsync('compromissos', compromissos);
}

export class RepositorioDeAnotacoesIndexedDb implements RepositorioDeAnotacoes {
  constructor(private readonly _db: BancoIndexedDb) {}
  listar = () => this._db.listarAsync<Anotacao>('anotacoes');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Anotacao>('anotacoes', id);
  salvar = (anotacao: Anotacao) => this._db.salvarAsync('anotacoes', anotacao);
  salvarLote = (anotacoes: Anotacao[]) => this._db.salvarEmLoteAsync('anotacoes', anotacoes);
}

export class RepositorioDeLembretesIndexedDb implements RepositorioDeLembretes {
  constructor(private readonly _db: BancoIndexedDb) {}
  listar = () => this._db.listarAsync<Lembrete>('lembretes');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Lembrete>('lembretes', id);
  salvar = (lembrete: Lembrete) => this._db.salvarAsync('lembretes', lembrete);
  salvarLote = (lembretes: Lembrete[]) => this._db.salvarEmLoteAsync('lembretes', lembretes);
}

export class RepositorioDeAnexosIndexedDb implements RepositorioDeAnexos {
  constructor(private readonly _db: BancoIndexedDb) {}
  listar = () => this._db.listarAsync<Anexo>('anexos');
  salvar = (anexo: Anexo) => this._db.salvarAsync('anexos', anexo);
  salvarLote = (anexos: Anexo[]) => this._db.salvarEmLoteAsync('anexos', anexos);
  salvarBinario = (binario: AnexoBinarioLocal) => this._db.salvarAsync('anexos_binarios', binario);
  obterBinario = (id: string) => this._db.obterPorIdAsync<AnexoBinarioLocal>('anexos_binarios', id);
  removerBinario = (id: string) => this._db.removerAsync('anexos_binarios', id);
}

export class RepositorioDePreferenciasIndexedDb implements RepositorioDePreferencias {
  constructor(private readonly _db: BancoIndexedDb) {}
  async obter(): Promise<PreferenciaVisual | null> {
    const lista = await this._db.listarAsync<PreferenciaVisual>('preferencias');
    return lista[0] ?? null;
  }
  salvar = (preferencia: PreferenciaVisual) => this._db.salvarAsync('preferencias', preferencia);
}

export class RepositorioDeFilaSyncIndexedDb implements RepositorioDeFilaDeSincronizacao {
  constructor(private readonly _db: BancoIndexedDb) {}
  listarTodas = () => this._db.listarAsync<OperacaoDeSincronizacao>('fila_sincronizacao');
  async listarPendentes(): Promise<OperacaoDeSincronizacao[]> {
    const todas = await this.listarTodas();
    return todas
      .filter((op) => op.estado === 'Pendente' || op.estado === 'ComFalha')
      .sort((a, b) => a.dataLocal.localeCompare(b.dataLocal));
  }
  salvar = (operacao: OperacaoDeSincronizacao) => this._db.salvarAsync('fila_sincronizacao', operacao);
  remover = (idOperacao: string) => this._db.removerAsync('fila_sincronizacao', idOperacao);
}

export class RepositorioDeSessaoLocalIndexedDb implements RepositorioDeSessaoLocal {
  constructor(private readonly _db: BancoIndexedDb) {}
  obter = () => this._db.obterPorIdAsync<SessaoLocal>('sessao_local', 'ativa');
  salvar = (sessao: SessaoLocal) => this._db.salvarAsync('sessao_local', sessao);
  limparBancoCompleto = () => this._db.limparTudoAsync();
}
