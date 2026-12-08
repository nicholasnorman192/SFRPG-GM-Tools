import { Routes } from "@angular/router";
import { AliensComponent } from "../../aliens/aliens";
import { HomeComponent } from "../../home/home";
import { CharterComponent } from "../../charter/charter";

export const COMMON_ROUTES: Routes = [
    { path: '', component: HomeComponent, pathMatch: 'full' },
    { path: 'aliens', component: AliensComponent },
    { path: 'charter', component: CharterComponent },
]