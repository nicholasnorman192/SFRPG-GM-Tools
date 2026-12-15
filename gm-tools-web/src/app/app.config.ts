import { HTTP_INTERCEPTORS, provideHttpClient, withInterceptorsFromDi, withXhr } from '@angular/common/http';
import {
  APP_ID,
  ApplicationConfig,
  inject,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideRouter, TitleStrategy } from '@angular/router';
import { AuthorizeInterceptor } from '@core/authorization/authorization-interceptor';
import { AuthService } from '@core/authorization/authorization-service';
import { AppTitleStrategy } from '@core/routing/app-title.strategy';

import { routes } from './app-routing.module';
import { API_BASE_URL } from './web-api-client';

export function getApiBaseUrl(): string {
  const url = document.getElementsByTagName('base')[0].href;
  return url.endsWith('/') ? url.slice(0, -1) : url;
}

export const appConfig: ApplicationConfig = {
  providers: [
    { provide: APP_ID, useValue: 'ng-cli-universal' },
    { provide: API_BASE_URL, useFactory: getApiBaseUrl, deps: [] },
    { provide: HTTP_INTERCEPTORS, useClass: AuthorizeInterceptor, multi: true },
    { provide: TitleStrategy, useClass: AppTitleStrategy },
    provideRouter(routes),
    provideBrowserGlobalErrorListeners(),
    provideAppInitializer(() => inject(AuthService).initialize()),
    provideHttpClient(withXhr(), withInterceptorsFromDi()),
  ],
};
