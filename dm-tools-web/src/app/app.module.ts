import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NavHeaderComponent } from '@core/layout/nav-header/nav-header';

@NgModule({
    imports: [
        NavHeaderComponent,
        FormsModule,
    ],
})
export class AppModule { }
