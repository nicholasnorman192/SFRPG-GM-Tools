import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

import { CharterComponent } from './charter';

const routes: Routes = [{ path: '', component: CharterComponent, title: 'Charter' }];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class CharterRoutingModule {}
