import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppModule } from './app.module';
import { NavHeaderComponent } from './core/layout/nav-header/nav-header';

@Component({
  imports: [AppModule, NavHeaderComponent, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class AppComponent {
  protected readonly title = signal('dm-tools-web');
}
