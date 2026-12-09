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
import { BancoSqlite } from '../local/sqlite/banco-sqlite';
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

export class RepositorioDeEspacosSqlite implements RepositorioDeEspacos {
  constructor(private readonly _db: BancoSqlite) {}
  listar = () => this._db.listarAsync<EspacoDeTrabalho>('espacos');
  obterPorId = (id: string) => this._db.obterPorIdAsync<EspacoDeTrabalho>('espacos', id);
  salvar = (espaco: EspacoDeTrabalho) => this._db.salvarAsync('espacos', espaco.id, espaco);
  salvarLote = (espacos: EspacoDeTrabalho[]) =>
    this._db.salvarEmLoteAsync('espacos', espacos.map((item) => ({ chave: item.id, item })));
}

export class RepositorioDeTarefasSqlite implements RepositorioDeTarefas {
  constructor(private readonly _db: BancoSqlite) {}
  listar = () => this._db.listarAsync<Tarefa>('tarefas');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Tarefa>('tarefas', id);
  salvar = (tarefa: Tarefa) => this._db.salvarAsync('tarefas', tarefa.id, tarefa);
  salvarLote = (tarefas: Tarefa[]) =>
    this._db.salvarEmLoteAsync('tarefas', tarefas.map((item) => ({ chave: item.id, item })));
}

export class RepositorioDeEtiquetasSqlite implements RepositorioDeEtiquetas {
  constructor(private readonly _db: BancoSqlite) {}
  listar = () => this._db.listarAsync<Etiqueta>('etiquetas');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Etiqueta>('etiquetas', id);
  salvar = (etiqueta: Etiqueta) => this._db.salvarAsync('etiquetas', etiqueta.id, etiqueta);
  salvarLote = (etiquetas: Etiqueta[]) =>
    this._db.salvarEmLoteAsync('etiquetas', etiquetas.map((item) => ({ chave: item.id, item })));
}

export class RepositorioDeQuadrosSqlite implements RepositorioDeQuadros {
  constructor(private readonly _db: BancoSqlite) {}
  listarQuadros = () => this._db.listarAsync<Quadro>('quadros');
  listarColunas = () => this._db.listarAsync<Coluna>('colunas');
  salvarQuadro = (quadro: Quadro) => this._db.salvarAsync('quadros', quadro.id, quadro);
  salvarQuadrosLote = (quadros: Quadro[]) =>
    this._db.salvarEmLoteAsync('quadros', quadros.map((item) => ({ chave: item.id, item })));
  salvarColuna = (coluna: Coluna) => this._db.salvarAsync('colunas', coluna.id, coluna);
  salvarColunasLote = (colunas: Coluna[]) =>
    this._db.salvarEmLoteAsync('colunas', colunas.map((item) => ({ chave: item.id, item })));
}

export class RepositorioDeCompromissosSqlite implements RepositorioDeCompromissos {
  constructor(private readonly _db: BancoSqlite) {}
  listar = () => this._db.listarAsync<Compromisso>('compromissos');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Compromisso>('compromissos', id);
  salvar = (compromisso: Compromisso) => this._db.salvarAsync('compromissos', compromisso.id, compromisso);
  salvarLote = (compromissos: Compromisso[]) =>
    this._db.salvarEmLoteAsync('compromissos', compromissos.map((item) => ({ chave: item.id, item })));
}

export class RepositorioDeAnotacoesSqlite implements RepositorioDeAnotacoes {
  constructor(private readonly _db: BancoSqlite) {}
  listar = () => this._db.listarAsync<Anotacao>('anotacoes');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Anotacao>('anotacoes', id);
  salvar = (anotacao: Anotacao) => this._db.salvarAsync('anotacoes', anotacao.id, anotacao);
  salvarLote = (anotacoes: Anotacao[]) =>
    this._db.salvarEmLoteAsync('anotacoes', anotacoes.map((item) => ({ chave: item.id, item })));
}

export class RepositorioDeLembretesSqlite implements RepositorioDeLembretes {
  constructor(private readonly _db: BancoSqlite) {}
  listar = () => this._db.listarAsync<Lembrete>('lembretes');
  obterPorId = (id: string) => this._db.obterPorIdAsync<Lembrete>('lembretes', id);
  salvar = (lembrete: Lembrete) => this._db.salvarAsync('lembretes', lembrete.id, lembrete);
  salvarLote = (lembretes: Lembrete[]) =>
    this._db.salvarEmLoteAsync('lembretes', lembretes.map((item) => ({ chave: item.id, item })));
}

export class RepositorioDeAnexosSqlite implements RepositorioDeAnexos {
  constructor(private readonly _db: BancoSqlite) {}
  listar = () => this._db.listarAsync<Anexo>('anexos');
  salvar = (anexo: Anexo) => this._db.salvarAsync('anexos', anexo.id, anexo);
  salvarLote = (anexos: Anexo[]) =>
    this._db.salvarEmLoteAsync('anexos', anexos.map((item) => ({ chave: item.id, item })));
  salvarBinario = (binario: AnexoBinarioLocal) => this._db.salvarAsync('anexos_binarios', binario.id, binario);
  obterBinario = (id: string) => this._db.obterPorIdAsync<AnexoBinarioLocal>('anexos_binarios', id);
  removerBinario = (id: string) => this._db.removerAsync('anexos_binarios', id);
}

export class RepositorioDePreferenciasSqlite implements RepositorioDePreferencias {
  constructor(private readonly _db: BancoSqlite) {}
  async obter(): Promise<PreferenciaVisual | null> {
    const lista = await this._db.listarAsync<PreferenciaVisual>('preferencias');
    return lista[0] ?? null;
  }
  salvar = (preferencia: PreferenciaVisual) => this._db.salvarAsync('preferencias', preferencia.id, preferencia);
}

export class RepositorioDeFilaSyncSqlite implements RepositorioDeFilaDeSincronizacao {
  constructor(private readonly _db: BancoSqlite) {}
  listarTodas = () => this._db.listarAsync<OperacaoDeSincronizacao>('fila_sincronizacao');
  async listarPendentes(): Promise<OperacaoDeSincronizacao[]> {
    const todas = await this.listarTodas();
    return todas
      .filter((op) => op.estado === 'Pendente' || op.estado === 'ComFalha')
      .sort((a, b) => a.dataLocal.localeCompare(b.dataLocal));
  }
  salvar = (operacao: OperacaoDeSincronizacao) =>
    this._db.salvarAsync('fila_sincronizacao', operacao.idOperacao, operacao);
  remover = (idOperacao: string) => this._db.removerAsync('fila_sincronizacao', idOperacao);
}

export class RepositorioDeSessaoLocalSqlite implements RepositorioDeSessaoLocal {
  constructor(private readonly _db: BancoSqlite) {}
  obter = () => this._db.obterPorIdAsync<SessaoLocal>('sessao_local', 'ativa');
  salvar = (sessao: SessaoLocal) => this._db.salvarAsync('sessao_local', sessao.id, sessao);
  limparBancoCompleto = () => this._db.limparTudoAsync();
}
