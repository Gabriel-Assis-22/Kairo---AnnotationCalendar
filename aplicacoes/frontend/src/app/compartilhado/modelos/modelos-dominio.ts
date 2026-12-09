export type PrioridadeTarefa = 'Baixa' | 'Media' | 'Alta' | 'Urgente';
export type SituacaoTarefa = 'Pendente' | 'EmAndamento' | 'Concluida';
export type TipoAlvoLembrete = 'Avulso' | 'Tarefa' | 'Compromisso';
export type CanalLembrete = 'NoApp' | 'Local';
export type TipoAlvoAnexo = 'Tarefa' | 'Anotacao' | 'Compromisso';
export type TemaVisual = 'Sistema' | 'Claro' | 'Escuro';
export type EstiloDeSuperficie = 'Padrao' | 'Glass';
export type PaletaId = 'oceano' | 'esmeralda' | 'ambar' | 'ametista';

export type TipoEntidadeSincronizacao =
  | 'EspacoDeTrabalho'
  | 'Quadro'
  | 'Coluna'
  | 'Etiqueta'
  | 'Tarefa'
  | 'Compromisso'
  | 'Anotacao'
  | 'Lembrete'
  | 'Anexo'
  | 'PreferenciaVisual';

export type TipoOperacaoSincronizacao = 'Criar' | 'Atualizar' | 'Excluir';
export type EstadoFilaOperacao = 'Pendente' | 'Sincronizando' | 'Sincronizada' | 'ComFalha' | 'ComConflito';

export interface UsuarioResumo {
  id: string;
  nome: string;
  email: string;
  fusoHorario: string;
  emailConfirmado: boolean;
}

export interface SessaoLocal {
  id: string; // sempre 'ativa'
  usuario: UsuarioResumo;
  ultimaAutenticacaoEm: string;
  ultimaAtividadeEm?: string;
}

export interface AutenticacaoResposta {
  accessToken: string;
  accessTokenExpiraEm: string;
  refreshToken: string | null;
  refreshTokenExpiraEm: string;
  usuario: UsuarioResumo;
}

export interface EspacoDeTrabalho {
  id: string;
  nome: string;
  descricao?: string | null;
  cor: string;
  icone: string;
  ehPadrao: boolean;
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluido: boolean;
  dataDeExclusao?: string | null;
}

export interface Coluna {
  id: string;
  quadroId: string;
  nome: string;
  posicao: number;
  ehColunaDeConclusao: boolean;
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluida: boolean;
  dataDeExclusao?: string | null;
}

export interface Quadro {
  id: string;
  espacoDeTrabalhoId: string;
  nome: string;
  descricao?: string | null;
  ehPadrao: boolean;
  colunas: Coluna[];
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluido: boolean;
  dataDeExclusao?: string | null;
}

export interface Etiqueta {
  id: string;
  espacoDeTrabalhoId: string;
  nome: string;
  cor: string;
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluida: boolean;
  dataDeExclusao?: string | null;
}

export interface Tarefa {
  id: string;
  espacoDeTrabalhoId: string;
  titulo: string;
  descricao?: string | null;
  dataDeInicio?: string | null;
  dataDePrazo?: string | null;
  prazoTemHorario: boolean;
  prioridade: PrioridadeTarefa;
  situacao: SituacaoTarefa;
  dataDeConclusao?: string | null;
  quadroId?: string | null;
  colunaId?: string | null;
  posicao: number;
  etiquetasIds: string[];
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluida: boolean;
  dataDeExclusao?: string | null;
}

export interface Compromisso {
  id: string;
  espacoDeTrabalhoId: string;
  titulo: string;
  descricao?: string | null;
  dataDeInicio: string;
  dataDeFim: string;
  diaInteiro: boolean;
  local?: string | null;
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluido: boolean;
  dataDeExclusao?: string | null;
}

export interface Anotacao {
  id: string;
  espacoDeTrabalhoId: string;
  titulo: string;
  conteudo: string;
  ehCopiaDeConflito: boolean;
  anotacaoOrigemId?: string | null;
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluida: boolean;
  dataDeExclusao?: string | null;
}

export interface Lembrete {
  id: string;
  espacoDeTrabalhoId: string;
  tipoAlvo: TipoAlvoLembrete;
  alvoId?: string | null;
  titulo: string;
  dataHoraDisparo: string;
  canal: CanalLembrete;
  ativo: boolean;
  disparado: boolean;
  dataDeDisparo?: string | null;
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluido: boolean;
  dataDeExclusao?: string | null;
}

export interface Anexo {
  id: string;
  espacoDeTrabalhoId: string;
  tipoAlvo: TipoAlvoAnexo;
  alvoId: string;
  nomeOriginal: string;
  tipoConteudo: string;
  tamanhoEmBytes: number;
  hashSha256: string;
  dataDeCriacao: string;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
  excluido: boolean;
  dataDeExclusao?: string | null;
  pendenteEnvio?: boolean;
}

export interface AnexoBinarioLocal {
  id: string;
  nomeOriginal: string;
  tipoConteudo: string;
  base64: string;
}

export interface PreferenciaVisual {
  id: string;
  tema: TemaVisual;
  estiloDeSuperficie: EstiloDeSuperficie;
  paletaId: PaletaId;
  efeitosReduzidos: boolean;
  dataDeAtualizacao: string;
  versao: number;
  sequenciaDeAlteracao: number;
}

export interface OperacaoDeSincronizacao {
  idOperacao: string;
  dispositivoId: string;
  entidadeId: string;
  tipoEntidade: TipoEntidadeSincronizacao;
  tipoOperacao: TipoOperacaoSincronizacao;
  versaoEsperada: number;
  dataLocal: string;
  camposAlterados?: string[];
  payload: unknown;
  tentativas: number;
  estado: EstadoFilaOperacao;
  ultimoErro?: string | null;
  proximaTentativaEm?: string | null;
}

export interface ResultadoOperacaoPush {
  idOperacao: string;
  tipoEntidade: TipoEntidadeSincronizacao;
  entidadeId: string;
  estado: 'Aplicada' | 'JaProcessada' | 'ConflitoMesclado' | 'ConflitoCopiaCriada' | 'Rejeitada';
  novaVersao?: number | null;
  sequenciaDeAlteracao?: number | null;
  entidadeConflitoId?: string | null;
  mensagem?: string | null;
}

export interface PushSincronizacaoResposta {
  processadoEm: string;
  cursorAtual: number;
  resultados: ResultadoOperacaoPush[];
}

export interface PullSincronizacaoResposta {
  cursorAnterior: number;
  novoCursor: number;
  temMais: boolean;
  servidorEm: string;
  espacosDeTrabalho: EspacoDeTrabalho[];
  quadros: Quadro[];
  colunas: Coluna[];
  etiquetas: Etiqueta[];
  tarefas: Tarefa[];
  compromissos: Compromisso[];
  anotacoes: Anotacao[];
  lembretes: Lembrete[];
  anexos: Anexo[];
  preferenciaVisual?: PreferenciaVisual | null;
}

export interface OpcaoPaleta {
  id: PaletaId;
  nome: string;
  descricao: string;
  corPrincipal: string;
  corSecundaria: string;
  corDestaque: string;
}

export const PALETAS_DISPONIVEIS: OpcaoPaleta[] = [
  {
    id: 'oceano',
    nome: 'Oceano',
    descricao: 'Neutros claros com azul profundo e contraste nitido.',
    corPrincipal: '#f4f6fa',
    corSecundaria: '#1f3a5f',
    corDestaque: '#2563eb'
  },
  {
    id: 'esmeralda',
    nome: 'Esmeralda',
    descricao: 'Tons serenos de verde petroleo para longas sessoes de foco.',
    corPrincipal: '#f3f7f5',
    corSecundaria: '#115e59',
    corDestaque: '#0f766e'
  },
  {
    id: 'ambar',
    nome: 'Ambar',
    descricao: 'Superficies quentes com destaque em ambar de alto contraste.',
    corPrincipal: '#faf7f2',
    corSecundaria: '#78350f',
    corDestaque: '#b45309'
  },
  {
    id: 'ametista',
    nome: 'Ametista',
    descricao: 'Base limpa com acentos violeta equilibrados.',
    corPrincipal: '#f7f5fb',
    corSecundaria: '#4c1d95',
    corDestaque: '#6d28d9'
  }
];
