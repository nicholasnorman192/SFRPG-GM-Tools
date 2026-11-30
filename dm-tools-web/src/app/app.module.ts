import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { NavHeaderComponent } from './core/layout/nav-header/nav-header';

export function getApiBaseUrl(): string {
    const url = document.getElementsByTagName('base')[0].href;
    return url.endsWith('/') ? url.slice(0, -1) : url;
}

@NgModule({
    imports: [
        NavHeaderComponent,
        FormsModule,
    ],
})
export class AppModule { }
