import { InjectionToken } from '@angular/core';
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

export interface RepositorioDeEspacos {
  listar(): Promise<EspacoDeTrabalho[]>;
  obterPorId(id: string): Promise<EspacoDeTrabalho | null>;
  salvar(espaco: EspacoDeTrabalho): Promise<void>;
  salvarLote(espacos: EspacoDeTrabalho[]): Promise<void>;
}

export interface RepositorioDeTarefas {
  listar(): Promise<Tarefa[]>;
  obterPorId(id: string): Promise<Tarefa | null>;
  salvar(tarefa: Tarefa): Promise<void>;
  salvarLote(tarefas: Tarefa[]): Promise<void>;
}

export interface RepositorioDeEtiquetas {
  listar(): Promise<Etiqueta[]>;
  obterPorId(id: string): Promise<Etiqueta | null>;
  salvar(etiqueta: Etiqueta): Promise<void>;
  salvarLote(etiquetas: Etiqueta[]): Promise<void>;
}

export interface RepositorioDeQuadros {
  listarQuadros(): Promise<Quadro[]>;
  listarColunas(): Promise<Coluna[]>;
  salvarQuadro(quadro: Quadro): Promise<void>;
  salvarQuadrosLote(quadros: Quadro[]): Promise<void>;
  salvarColuna(coluna: Coluna): Promise<void>;
  salvarColunasLote(colunas: Coluna[]): Promise<void>;
}

export interface RepositorioDeCompromissos {
  listar(): Promise<Compromisso[]>;
  obterPorId(id: string): Promise<Compromisso | null>;
  salvar(compromisso: Compromisso): Promise<void>;
  salvarLote(compromissos: Compromisso[]): Promise<void>;
}

export interface RepositorioDeAnotacoes {
  listar(): Promise<Anotacao[]>;
  obterPorId(id: string): Promise<Anotacao | null>;
  salvar(anotacao: Anotacao): Promise<void>;
  salvarLote(anotacoes: Anotacao[]): Promise<void>;
}

export interface RepositorioDeLembretes {
  listar(): Promise<Lembrete[]>;
  obterPorId(id: string): Promise<Lembrete | null>;
  salvar(lembrete: Lembrete): Promise<void>;
  salvarLote(lembretes: Lembrete[]): Promise<void>;
}

export interface RepositorioDeAnexos {
  listar(): Promise<Anexo[]>;
  salvar(anexo: Anexo): Promise<void>;
  salvarLote(anexos: Anexo[]): Promise<void>;
  salvarBinario(binario: AnexoBinarioLocal): Promise<void>;
  obterBinario(id: string): Promise<AnexoBinarioLocal | null>;
  removerBinario(id: string): Promise<void>;
}

export interface RepositorioDePreferencias {
  obter(): Promise<PreferenciaVisual | null>;
  salvar(preferencia: PreferenciaVisual): Promise<void>;
}

export interface RepositorioDeFilaDeSincronizacao {
  listarTodas(): Promise<OperacaoDeSincronizacao[]>;
  listarPendentes(): Promise<OperacaoDeSincronizacao[]>;
  salvar(operacao: OperacaoDeSincronizacao): Promise<void>;
  remover(idOperacao: string): Promise<void>;
}

export interface RepositorioDeSessaoLocal {
  obter(): Promise<SessaoLocal | null>;
  salvar(sessao: SessaoLocal): Promise<void>;
  limparBancoCompleto(): Promise<void>;
}

export const REPOSITORIO_ESPACOS = new InjectionToken<RepositorioDeEspacos>('REPOSITORIO_ESPACOS');
export const REPOSITORIO_TAREFAS = new InjectionToken<RepositorioDeTarefas>('REPOSITORIO_TAREFAS');
export const REPOSITORIO_ETIQUETAS = new InjectionToken<RepositorioDeEtiquetas>('REPOSITORIO_ETIQUETAS');
export const REPOSITORIO_QUADROS = new InjectionToken<RepositorioDeQuadros>('REPOSITORIO_QUADROS');
export const REPOSITORIO_COMPROMISSOS = new InjectionToken<RepositorioDeCompromissos>('REPOSITORIO_COMPROMISSOS');
export const REPOSITORIO_ANOTACOES = new InjectionToken<RepositorioDeAnotacoes>('REPOSITORIO_ANOTACOES');
export const REPOSITORIO_LEMBRETES = new InjectionToken<RepositorioDeLembretes>('REPOSITORIO_LEMBRETES');
export const REPOSITORIO_ANEXOS = new InjectionToken<RepositorioDeAnexos>('REPOSITORIO_ANEXOS');
export const REPOSITORIO_PREFERENCIAS = new InjectionToken<RepositorioDePreferencias>('REPOSITORIO_PREFERENCIAS');
export const REPOSITORIO_FILA_SYNC = new InjectionToken<RepositorioDeFilaDeSincronizacao>('REPOSITORIO_FILA_SYNC');
export const REPOSITORIO_SESSAO_LOCAL = new InjectionToken<RepositorioDeSessaoLocal>('REPOSITORIO_SESSAO_LOCAL');
