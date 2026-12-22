import { ApplicationConfig, provideBrowserGlobalErrorListeners, isDevMode } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { providePrimeNG } from 'primeng/config';
import { ConfirmationService } from 'primeng/api';
import Aura from '@primeuix/themes/aura';
import { provideServiceWorker } from '@angular/service-worker';
import { authInterceptor } from './core/auth/interceptors/auth.interceptor';
import { coldStartInterceptor } from './core/interceptors/cold-start.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor, coldStartInterceptor])),
    ConfirmationService,
    providePrimeNG({
      theme: {
        preset: Aura,
        options: {
          cssLayer: {
            name: 'primeng',
            order: 'theme, base, primeng',
          },
        },
      },
      license:
        'eyJpZCI6IjEyZjQ5NzhmLWQ4NTgtNDdhYi05ZDM3LTMxNmEyMWY4M2EyZSIsInByb2R1Y3QiOiJwcmltZXVpIiwidGllciI6ImNvbW11bml0eSIsInR5cGUiOiJkZXYiLCJpYXQiOjE3OTY3NTk0MzAsImV4cCI6MTgyODI5NTQzMH0.q76dmfml3awtQYhBgZR01hF7TlCaQXg1gGTY9l6VsB_SZYvHEvGCVEqZ0Ud8FNmQqDsgBXf79B-xFpJXpF1KCw',
    }),
    provideServiceWorker('ngsw-worker.js', {
      enabled: !isDevMode(),
      registrationStrategy: 'registerWhenStable:30000',
    }),
  ],
};
