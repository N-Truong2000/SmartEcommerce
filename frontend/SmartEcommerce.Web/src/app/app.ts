import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { AuthService } from './auth/auth.service';

@Component({
  imports: [RouterOutlet, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly authService = inject(AuthService);

  protected readonly title = signal('SmartEcommerce');
  protected email = '';
  protected password = '';
  protected readonly formError = signal<string | null>(null);

  protected onLogin(): void {
    const trimmedEmail = this.email.trim();
    if (!trimmedEmail || !this.password) {
      this.formError.set('Vui lòng nhập đầy đủ email và mật khẩu.');
      return;
    }

    this.formError.set(null);
    this.authService.login({ email: trimmedEmail, password: this.password }).subscribe({
      next: () => {
        this.password = '';
      },
      error: () => {
        // Error message is already stored in authService.error()
      },
    });
  }

  protected onLogout(): void {
    this.formError.set(null);
    this.authService.logout().subscribe();
  }
}
