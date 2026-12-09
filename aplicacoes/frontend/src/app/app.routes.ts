import { Routes } from '@angular/router';
import { autenticacaoGuard } from './nucleo/autenticacao/auth.guard';

export const APP_ROUTES: Routes = [
  {
    path: 'entrar',
    loadComponent: () => import('./funcionalidades/autenticacao/entrar.page').then((m) => m.EntrarPage)
  },
  {
    path: 'app',
    canActivate: [autenticacaoGuard],
    loadComponent: () => import('./layout/shell-principal.component').then((m) => m.ShellPrincipalComponent),
    children: [
      {
        path: 'inicio',
        loadComponent: () => import('./funcionalidades/inicio/inicio.page').then((m) => m.InicioPage)
      },
      {
        path: 'tarefas',
        loadComponent: () => import('./funcionalidades/tarefas/tarefas.page').then((m) => m.TarefasPage)
      },
      {
        path: 'quadro',
        loadComponent: () => import('./funcionalidades/quadro/quadro.page').then((m) => m.QuadroPage)
      },
      {
        path: 'calendario',
        loadComponent: () => import('./funcionalidades/calendario/calendario.page').then((m) => m.CalendarioPage)
      },
      {
        path: 'anotacoes',
        loadComponent: () => import('./funcionalidades/anotacoes/anotacoes.page').then((m) => m.AnotacoesPage)
      },
      {
        path: 'lembretes',
        loadComponent: () => import('./funcionalidades/lembretes/lembretes.page').then((m) => m.LembretesPage)
      },
      {
        path: 'preferencias',
        loadComponent: () => import('./funcionalidades/preferencias/preferencias.page').then((m) => m.PreferenciasPage)
      },
      {
        path: '',
        redirectTo: 'inicio',
        pathMatch: 'full'
      }
    ]
  },
  {
    path: '',
    redirectTo: 'app/inicio',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'app/inicio'
  }
];
