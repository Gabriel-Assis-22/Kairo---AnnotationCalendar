export type NomeColecaoLocal =
  | 'espacos'
  | 'quadros'
  | 'colunas'
  | 'etiquetas'
  | 'tarefas'
  | 'compromissos'
  | 'anotacoes'
  | 'lembretes'
  | 'anexos'
  | 'anexos_binarios'
  | 'preferencias'
  | 'fila_sincronizacao'
  | 'sessao_local';

const NOME_BANCO = 'kairo_offline_db';
const VERSAO_BANCO = 1;

const TODAS_COLECOES: Array<{ nome: NomeColecaoLocal; chave: string }> = [
  { nome: 'espacos', chave: 'id' },
  { nome: 'quadros', chave: 'id' },
  { nome: 'colunas', chave: 'id' },
  { nome: 'etiquetas', chave: 'id' },
  { nome: 'tarefas', chave: 'id' },
  { nome: 'compromissos', chave: 'id' },
  { nome: 'anotacoes', chave: 'id' },
  { nome: 'lembretes', chave: 'id' },
  { nome: 'anexos', chave: 'id' },
  { nome: 'anexos_binarios', chave: 'id' },
  { nome: 'preferencias', chave: 'id' },
  { nome: 'fila_sincronizacao', chave: 'idOperacao' },
  { nome: 'sessao_local', chave: 'id' }
];

export class BancoIndexedDb {
  private _dbPromise: Promise<IDBDatabase> | null = null;

  private abrirAsync(): Promise<IDBDatabase> {
    if (this._dbPromise) return this._dbPromise;

    this._dbPromise = new Promise<IDBDatabase>((resolve, reject) => {
      const requisicao = indexedDB.open(NOME_BANCO, VERSAO_BANCO);

      requisicao.onupgradeneeded = () => {
        const db = requisicao.result;
        for (const colecao of TODAS_COLECOES) {
          if (!db.objectStoreNames.contains(colecao.nome)) {
            db.createObjectStore(colecao.nome, { keyPath: colecao.chave });
          }
        }
      };

      requisicao.onsuccess = () => resolve(requisicao.result);
      requisicao.onerror = () => reject(requisicao.error ?? new Error('Falha ao abrir IndexedDB.'));
    });

    return this._dbPromise;
  }

  async listarAsync<T>(colecao: NomeColecaoLocal): Promise<T[]> {
    const db = await this.abrirAsync();
    return new Promise<T[]>((resolve, reject) => {
      const tx = db.transaction(colecao, 'readonly');
      const store = tx.objectStore(colecao);
      const req = store.getAll();
      req.onsuccess = () => resolve((req.result as T[]) ?? []);
      req.onerror = () => reject(req.error);
    });
  }

  async obterPorIdAsync<T>(colecao: NomeColecaoLocal, id: string): Promise<T | null> {
    const db = await this.abrirAsync();
    return new Promise<T | null>((resolve, reject) => {
      const tx = db.transaction(colecao, 'readonly');
      const store = tx.objectStore(colecao);
      const req = store.get(id);
      req.onsuccess = () => resolve((req.result as T) ?? null);
      req.onerror = () => reject(req.error);
    });
  }

  async salvarAsync<T>(colecao: NomeColecaoLocal, item: T): Promise<void> {
    const db = await this.abrirAsync();
    return new Promise<void>((resolve, reject) => {
      const tx = db.transaction(colecao, 'readwrite');
      tx.objectStore(colecao).put(item);
      tx.oncomplete = () => resolve();
      tx.onerror = () => reject(tx.error);
    });
  }

  async salvarEmLoteAsync<T>(colecao: NomeColecaoLocal, itens: T[]): Promise<void> {
    if (itens.length === 0) return;
    const db = await this.abrirAsync();
    return new Promise<void>((resolve, reject) => {
      const tx = db.transaction(colecao, 'readwrite');
      const store = tx.objectStore(colecao);
      for (const item of itens) {
        store.put(item);
      }
      tx.oncomplete = () => resolve();
      tx.onerror = () => reject(tx.error);
    });
  }

  async removerAsync(colecao: NomeColecaoLocal, id: string): Promise<void> {
    const db = await this.abrirAsync();
    return new Promise<void>((resolve, reject) => {
      const tx = db.transaction(colecao, 'readwrite');
      tx.objectStore(colecao).delete(id);
      tx.oncomplete = () => resolve();
      tx.onerror = () => reject(tx.error);
    });
  }

  async limparTudoAsync(): Promise<void> {
    const db = await this.abrirAsync();
    return new Promise<void>((resolve, reject) => {
      const nomes = TODAS_COLECOES.map((c) => c.nome);
      const tx = db.transaction(nomes, 'readwrite');
      for (const nome of nomes) {
        tx.objectStore(nome).clear();
      }
      tx.oncomplete = () => resolve();
      tx.onerror = () => reject(tx.error);
    });
  }
}
