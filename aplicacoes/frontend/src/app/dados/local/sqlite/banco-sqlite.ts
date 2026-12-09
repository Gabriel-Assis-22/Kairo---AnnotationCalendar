import { Capacitor } from '@capacitor/core';
import { CapacitorSQLite, SQLiteConnection, SQLiteDBConnection } from '@capacitor-community/sqlite';
import { NomeColecaoLocal } from '../indexeddb/banco-indexeddb';

const NOME_BANCO_SQLITE = 'kairo_android_db';
const TABELAS_SQLITE: NomeColecaoLocal[] = [
  'espacos',
  'quadros',
  'colunas',
  'etiquetas',
  'tarefas',
  'compromissos',
  'anotacoes',
  'lembretes',
  'anexos',
  'anexos_binarios',
  'preferencias',
  'fila_sincronizacao',
  'sessao_local'
];

export class BancoSqlite {
  private readonly _sqlite = new SQLiteConnection(CapacitorSQLite);
  private _conexaoPromise: Promise<SQLiteDBConnection> | null = null;

  private abrirAsync(): Promise<SQLiteDBConnection> {
    if (this._conexaoPromise) return this._conexaoPromise;

    this._conexaoPromise = (async () => {
      if (!Capacitor.isNativePlatform()) {
        throw new Error('SQLite nativo disponivel apenas no Android.');
      }

      const consistencia = await this._sqlite.checkConnectionsConsistency();
      const conectado = (await this._sqlite.isConnection(NOME_BANCO_SQLITE, false)).result;
      const db =
        consistencia.result && conectado
          ? await this._sqlite.retrieveConnection(NOME_BANCO_SQLITE, false)
          : await this._sqlite.createConnection(NOME_BANCO_SQLITE, false, 'no-encryption', 1, false);

      await db.open();

      const comandosSchema = TABELAS_SQLITE.map(
        (tabela) =>
          `CREATE TABLE IF NOT EXISTS ${tabela} (chave TEXT PRIMARY KEY NOT NULL, dados_json TEXT NOT NULL, atualizado_em TEXT NOT NULL);`
      ).join('\n');

      await db.execute(comandosSchema);
      return db;
    })();

    return this._conexaoPromise;
  }

  async listarAsync<T>(tabela: NomeColecaoLocal): Promise<T[]> {
    const db = await this.abrirAsync();
    const resultado = await db.query(`SELECT dados_json FROM ${tabela};`);
    return (resultado.values ?? []).map((linha) => JSON.parse(linha.dados_json) as T);
  }

  async obterPorIdAsync<T>(tabela: NomeColecaoLocal, chave: string): Promise<T | null> {
    const db = await this.abrirAsync();
    const resultado = await db.query(`SELECT dados_json FROM ${tabela} WHERE chave = ? LIMIT 1;`, [chave]);
    const primeiro = resultado.values?.[0];
    return primeiro ? (JSON.parse(primeiro.dados_json) as T) : null;
  }

  async salvarAsync<T>(tabela: NomeColecaoLocal, chave: string, item: T): Promise<void> {
    const db = await this.abrirAsync();
    await db.run(
      `INSERT OR REPLACE INTO ${tabela} (chave, dados_json, atualizado_em) VALUES (?, ?, ?);`,
      [chave, JSON.stringify(item), new Date().toISOString()]
    );
  }

  async salvarEmLoteAsync<T>(tabela: NomeColecaoLocal, registros: Array<{ chave: string; item: T }>): Promise<void> {
    if (registros.length === 0) return;
    const db = await this.abrirAsync();
    const agora = new Date().toISOString();
    const statements = registros.map((r) => ({
      statement: `INSERT OR REPLACE INTO ${tabela} (chave, dados_json, atualizado_em) VALUES (?, ?, ?);`,
      values: [r.chave, JSON.stringify(r.item), agora]
    }));
    await db.executeSet(statements);
  }

  async removerAsync(tabela: NomeColecaoLocal, chave: string): Promise<void> {
    const db = await this.abrirAsync();
    await db.run(`DELETE FROM ${tabela} WHERE chave = ?;`, [chave]);
  }

  async limparTudoAsync(): Promise<void> {
    const db = await this.abrirAsync();
    const sql = TABELAS_SQLITE.map((t) => `DELETE FROM ${t};`).join('\n');
    await db.execute(sql);
  }
}
