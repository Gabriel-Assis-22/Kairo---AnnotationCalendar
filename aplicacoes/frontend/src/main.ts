import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { isDevMode } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { provideServiceWorker } from '@angular/service-worker';
import { provideIonicAngular } from '@ionic/angular';
import { AppComponent } from './app/app.component';
import { APP_ROUTES } from './app/app.routes';
import { fornecerRepositoriosLocais } from './app/dados/repositorios/repositorios.providers';
import { authInterceptor } from './app/nucleo/interceptadores/auth.interceptor';

bootstrapApplication(AppComponent, {
  providers: [
    provideIonicAngular({ mode: 'md' }),
    provideRouter(APP_ROUTES),
    provideHttpClient(withInterceptors([authInterceptor])),
    provideServiceWorker('ngsw-worker.js', {
      enabled: !isDevMode(),
      registrationStrategy: 'registerWhenStable:30000'
    }),
    ...fornecerRepositoriosLocais()
  ]
}).catch((erro) => {
  console.error('Falha ao inicializar aplicacao Kairo:', erro);
});
