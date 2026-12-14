import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '@core/authorization/authorization-service';
import { firstValueFrom } from 'rxjs';

const MIN_PASSWORD_LENGTH = 6;

@Component({
  imports: [],
  selector: 'app-register',
  styleUrl: './register.css',
  templateUrl: './register.html',
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);
  private changeDetectorRef = inject(ChangeDetectorRef);

  email = '';
  password = '';
  emailTouched = false;
  passwordTouched = false;
  error = '';

  readonly minPasswordLength = MIN_PASSWORD_LENGTH;

  get emailValid() {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.email);
  }
  get passwordValid() {
    return this.password.length >= MIN_PASSWORD_LENGTH;
  }

  async register() {
    this.error = '';
    this.emailTouched = true;
    this.passwordTouched = true;

    if (!this.emailValid || !this.passwordValid) {
      return;
    }

    try {
      await firstValueFrom(this.authService.register(this.email, this.password));
      await this.router.navigate(['/login']);
    } catch {
      this.error = 'Registration failed. Please try again.';
      this.changeDetectorRef.detectChanges();
    }
  }
}
