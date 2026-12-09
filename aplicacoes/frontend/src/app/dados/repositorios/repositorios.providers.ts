import { Provider } from '@angular/core';
import { Capacitor } from '@capacitor/core';
import { BancoIndexedDb } from '../local/indexeddb/banco-indexeddb';
import { BancoSqlite } from '../local/sqlite/banco-sqlite';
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
  REPOSITORIO_SESSAO_LOCAL,
  REPOSITORIO_TAREFAS
} from './repositorios-contratos';
import {
  RepositorioDeAnexosIndexedDb,
  RepositorioDeAnotacoesIndexedDb,
  RepositorioDeCompromissosIndexedDb,
  RepositorioDeEspacosIndexedDb,
  RepositorioDeEtiquetasIndexedDb,
  RepositorioDeFilaSyncIndexedDb,
  RepositorioDeLembretesIndexedDb,
  RepositorioDePreferenciasIndexedDb,
  RepositorioDeQuadrosIndexedDb,
  RepositorioDeSessaoLocalIndexedDb,
  RepositorioDeTarefasIndexedDb
} from './repositorios-indexeddb';
import {
  RepositorioDeAnexosSqlite,
  RepositorioDeAnotacoesSqlite,
  RepositorioDeCompromissosSqlite,
  RepositorioDeEspacosSqlite,
  RepositorioDeEtiquetasSqlite,
  RepositorioDeFilaSyncSqlite,
  RepositorioDeLembretesSqlite,
  RepositorioDePreferenciasSqlite,
  RepositorioDeQuadrosSqlite,
  RepositorioDeSessaoLocalSqlite,
  RepositorioDeTarefasSqlite
} from './repositorios-sqlite';

export function fornecerRepositoriosLocais(): Provider[] {
  const ehNativo = Capacitor.isNativePlatform();
  const bancoIndexedDb = ehNativo ? null : new BancoIndexedDb();
  const bancoSqlite = ehNativo ? new BancoSqlite() : null;

  return [
    {
      provide: REPOSITORIO_ESPACOS,
      useValue: ehNativo ? new RepositorioDeEspacosSqlite(bancoSqlite!) : new RepositorioDeEspacosIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_TAREFAS,
      useValue: ehNativo ? new RepositorioDeTarefasSqlite(bancoSqlite!) : new RepositorioDeTarefasIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_ETIQUETAS,
      useValue: ehNativo ? new RepositorioDeEtiquetasSqlite(bancoSqlite!) : new RepositorioDeEtiquetasIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_QUADROS,
      useValue: ehNativo ? new RepositorioDeQuadrosSqlite(bancoSqlite!) : new RepositorioDeQuadrosIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_COMPROMISSOS,
      useValue: ehNativo
        ? new RepositorioDeCompromissosSqlite(bancoSqlite!)
        : new RepositorioDeCompromissosIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_ANOTACOES,
      useValue: ehNativo ? new RepositorioDeAnotacoesSqlite(bancoSqlite!) : new RepositorioDeAnotacoesIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_LEMBRETES,
      useValue: ehNativo ? new RepositorioDeLembretesSqlite(bancoSqlite!) : new RepositorioDeLembretesIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_ANEXOS,
      useValue: ehNativo ? new RepositorioDeAnexosSqlite(bancoSqlite!) : new RepositorioDeAnexosIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_PREFERENCIAS,
      useValue: ehNativo
        ? new RepositorioDePreferenciasSqlite(bancoSqlite!)
        : new RepositorioDePreferenciasIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_FILA_SYNC,
      useValue: ehNativo ? new RepositorioDeFilaSyncSqlite(bancoSqlite!) : new RepositorioDeFilaSyncIndexedDb(bancoIndexedDb!)
    },
    {
      provide: REPOSITORIO_SESSAO_LOCAL,
      useValue: ehNativo
        ? new RepositorioDeSessaoLocalSqlite(bancoSqlite!)
        : new RepositorioDeSessaoLocalIndexedDb(bancoIndexedDb!)
    }
  ];
}
