import { ApplicationConfig, provideZoneChangeDetection } from '@angular/core';
import { provideRouter, withComponentInputBinding, withHashLocation } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { routes } from './app.routes';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { errorInterceptor } from './core/interceptors/error.interceptor';
import { demoApiInterceptor } from './core/demo/demo.interceptor';
import { environment } from '../environments/environment';

// GitHub Pages serves `index.html` only at the root: a deep path such as
// /dispatch/deliveries would 404. Hash routing keeps every route inside the page.
// The API-backed build keeps clean paths so the .NET fallback can route them.
const routerFeatures = environment.demo
  ? [withComponentInputBinding(), withHashLocation()]
  : [withComponentInputBinding()];

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes, ...routerFeatures),
    provideHttpClient(
      withInterceptors(environment.demo
        ? [demoApiInterceptor, authInterceptor, errorInterceptor]
        : [authInterceptor, errorInterceptor]),
    ),
    provideAnimations(),
  ],
};
