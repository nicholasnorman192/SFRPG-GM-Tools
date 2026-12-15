import { Routes } from '@angular/router';
import { AliensComponent } from '@features/aliens/aliens';
import { HomeComponent } from '@features/home/home';
import { CharterComponent } from '@features/charter/charter';
import { RegisterComponent } from '@features/register/register';
import { LoginComponent } from '@features/login/login';

export const COMMON_ROUTES: Routes = [
  { path: '', component: HomeComponent, pathMatch: 'full', title: 'Home' },
  { path: 'aliens', component: AliensComponent, title: 'Aliens' },
  { path: 'charter', component: CharterComponent, title: 'Charter' },
  { path: 'register', component: RegisterComponent, title: 'Register' },
  { path: 'login', component: LoginComponent, title: 'Login' },
];
