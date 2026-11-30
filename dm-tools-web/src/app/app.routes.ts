import { Routes } from '@angular/router';
import { HomeComponent } from './home/home';
import { AliensComponent } from './aliens/aliens';

export const routes: Routes = [
    { path: '', component: HomeComponent, pathMatch: 'full' },
    { path: 'aliens', component: AliensComponent },
];
