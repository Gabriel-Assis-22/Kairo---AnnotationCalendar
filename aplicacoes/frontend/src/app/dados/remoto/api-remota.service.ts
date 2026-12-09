import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom, timeout } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  Anexo,
  AutenticacaoResposta,
  OperacaoDeSincronizacao,
  PullSincronizacaoResposta,
  PushSincronizacaoResposta,
  TipoAlvoAnexo,
  UsuarioResumo
} from '../../compartilhado/modelos/modelos-dominio';
import { ServicoDePlataforma } from '../../nucleo/plataforma/servico-de-plataforma';

@Injectable({ providedIn: 'root' })
export class ApiRemotaService {
  private readonly _http = inject(HttpClient);
  private readonly _plataforma = inject(ServicoDePlataforma);
  private readonly _baseUrl = environment.apiBaseUrl;
  private readonly _timeoutMs = environment.timeoutRequisicaoMs;

  private opcoesPadrao() {
    let headers = new HttpHeaders();
    if (this._plataforma.ehAndroid) {
      headers = headers.set('X-Kairo-Plataforma', 'android');
    }
    return {
      headers,
      withCredentials: true
    };
  }

  registrarAsync(payload: {
    nome: string;
    email: string;
    senha: string;
    fusoHorario: string;
    dispositivoId: string;
  }): Promise<AutenticacaoResposta> {
    return firstValueFrom(
      this._http
        .post<AutenticacaoResposta>(`${this._baseUrl}/autenticacao/registrar`, payload, this.opcoesPadrao())
        .pipe(timeout(this._timeoutMs))
    );
  }

  loginAsync(payload: {
    email: string;
    senha: string;
    dispositivoId: string;
  }): Promise<AutenticacaoResposta> {
    return firstValueFrom(
      this._http
        .post<AutenticacaoResposta>(`${this._baseUrl}/autenticacao/login`, payload, this.opcoesPadrao())
        .pipe(timeout(this._timeoutMs))
    );
  }

  renovarTokenAsync(payload: {
    refreshToken?: string | null;
    dispositivoId: string;
  }): Promise<AutenticacaoResposta> {
    return firstValueFrom(
      this._http
        .post<AutenticacaoResposta>(`${this._baseUrl}/autenticacao/renovar`, payload, this.opcoesPadrao())
        .pipe(timeout(this._timeoutMs))
    );
  }

  logoutAsync(refreshToken?: string | null): Promise<void> {
    return firstValueFrom(
      this._http
        .post<void>(`${this._baseUrl}/autenticacao/logout`, { refreshToken: refreshToken ?? null }, this.opcoesPadrao())
        .pipe(timeout(15000))
    );
  }

  solicitarRecuperacaoSenhaAsync(email: string): Promise<{ mensagem: string }> {
    return firstValueFrom(
      this._http
        .post<{ mensagem: string }>(
          `${this._baseUrl}/autenticacao/recuperar-senha`,
          { email },
          this.opcoesPadrao()
        )
        .pipe(timeout(this._timeoutMs))
    );
  }

  obterPerfilAsync(): Promise<UsuarioResumo> {
    return firstValueFrom(
      this._http
        .get<UsuarioResumo>(`${this._baseUrl}/autenticacao/perfil`, this.opcoesPadrao())
        .pipe(timeout(this._timeoutMs))
    );
  }

  pushSincronizacaoAsync(
    dispositivoId: string,
    operacoes: OperacaoDeSincronizacao[]
  ): Promise<PushSincronizacaoResposta> {
    const corpo = {
      dispositivoId,
      operacoes: operacoes.map((op) => ({
        idOperacao: op.idOperacao,
        dispositivoId: op.dispositivoId,
        tipoEntidade: op.tipoEntidade,
        entidadeId: op.entidadeId,
        tipoOperacao: op.tipoOperacao,
        versaoEsperada: op.versaoEsperada,
        dataLocal: op.dataLocal,
        camposAlterados: op.camposAlterados ?? null,
        payload: op.payload ?? null
      }))
    };

    return firstValueFrom(
      this._http
        .post<PushSincronizacaoResposta>(`${this._baseUrl}/sincronizacao/push`, corpo, this.opcoesPadrao())
        .pipe(timeout(this._timeoutMs))
    );
  }

  pullSincronizacaoAsync(cursor: number, limite = 100): Promise<PullSincronizacaoResposta> {
    return firstValueFrom(
      this._http
        .get<PullSincronizacaoResposta>(
          `${this._baseUrl}/sincronizacao/pull?cursor=${cursor}&limite=${limite}`,
          this.opcoesPadrao()
        )
        .pipe(timeout(this._timeoutMs))
    );
  }

  enviarAnexoAsync(
    id: string,
    espacoDeTrabalhoId: string,
    tipoAlvo: TipoAlvoAnexo,
    alvoId: string,
    arquivo: Blob,
    nomeOriginal: string
  ): Promise<Anexo> {
    const form = new FormData();
    form.append('id', id);
    form.append('espacoDeTrabalhoId', espacoDeTrabalhoId);
    form.append('tipoAlvo', tipoAlvo);
    form.append('alvoId', alvoId);
    form.append('arquivo', arquivo, nomeOriginal);

    return firstValueFrom(
      this._http
        .post<Anexo>(`${this._baseUrl}/anexos`, form, this.opcoesPadrao())
        .pipe(timeout(this._timeoutMs))
    );
  }

  baixarAnexoAsync(anexoId: string): Promise<Blob> {
    return firstValueFrom(
      this._http
        .get(`${this._baseUrl}/anexos/${anexoId}/download`, {
          ...this.opcoesPadrao(),
          responseType: 'blob'
        })
        .pipe(timeout(this._timeoutMs))
    );
  }
}
