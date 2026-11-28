import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { RouterModule } from '@angular/router';

import { NavHeaderComponent } from './core/layout/nav-header/nav-header';
import { HomeComponent } from './home/home';
// import { API_BASE_URL } from './web-api-client';

export function getApiBaseUrl(): string {
    const url = document.getElementsByTagName('base')[0].href;
    return url.endsWith('/') ? url.slice(0, -1) : url;
}

@NgModule({
    imports: [
        NavHeaderComponent,
        BrowserModule,
        FormsModule,
        RouterModule.forRoot([
            { path: '', component: HomeComponent, pathMatch: 'full' },
        ])
    ],
})
export class AppModule { }
