import { provideHttpClient, withInterceptorsFromDi, withXhr } from '@angular/common/http';
import { APP_ID, ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, TitleStrategy } from '@angular/router';

import { routes } from './app.routes';
import { API_BASE_URL } from './web-api-client';
import { AppTitleStrategy } from '@core/routing/app-title.strategy';

export function getApiBaseUrl(): string {
  const url = document.getElementsByTagName('base')[0].href;
  return url.endsWith('/') ? url.slice(0, -1) : url;
}

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(withXhr(), withInterceptorsFromDi()),
    { provide: APP_ID, useValue: 'ng-cli-universal' },
    { provide: API_BASE_URL, useFactory: getApiBaseUrl, deps: [] },
    { provide: TitleStrategy, useClass: AppTitleStrategy }
  ],
};
