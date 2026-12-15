import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

import { AliensComponent } from './aliens';

const routes: Routes = [{ path: '', component: AliensComponent, title: 'Aliens' }];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AliensRoutingModule {}
