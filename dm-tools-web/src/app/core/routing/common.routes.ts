import { Routes } from "@angular/router";
import { AliensComponent } from "@features/aliens/aliens";
import { HomeComponent } from "@features/home/home";
import { CharterComponent } from "@features/charter/charter";

export const COMMON_ROUTES: Routes = [
    { path: '', component: HomeComponent, pathMatch: 'full' },
    { path: 'aliens', component: AliensComponent },
    { path: 'charter', component: CharterComponent },
]