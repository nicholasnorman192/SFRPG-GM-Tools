import { AsyncPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '@core/authorization/authorization-service';

@Component({
  imports: [RouterLink, RouterLinkActive, AsyncPipe],
  selector: 'app-nav-header',
  styleUrl: './nav-header.css',
  templateUrl: './nav-header.html',
})
export class NavHeaderComponent {
  private authService = inject(AuthService);
  private router = inject(Router);

  isAuthenticated$ = this.authService.isAuthenticated$;

  logout(event: Event): void {
    event.preventDefault();
    this.authService.logout().subscribe({
      next: () => this.router.navigate(['/login']),
    });
  }
}
