import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter, map, startWith } from 'rxjs';
import { AuthService } from './auth/auth.service';

@Component({
  imports: [RouterOutlet, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly title = signal('SmartEcommerce');
  protected email = '';
  protected password = '';
  protected readonly formError = signal<string | null>(null);
  protected readonly activeFlow = signal<'legacy' | 'keycloak' | null>(null);
  protected readonly isCallbackRoute = toSignal(
    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      map((event) => event.urlAfterRedirects.startsWith('/auth/callback')),
      startWith(this.router.url.startsWith('/auth/callback')),
    ),
    { initialValue: this.router.url.startsWith('/auth/callback') },
  );

  protected onLogin(): void {
    const trimmedEmail = this.email.trim();
    if (!trimmedEmail || !this.password) {
      this.formError.set('Vui lòng nhập đầy đủ email và mật khẩu.');
      return;
    }

    this.formError.set(null);
    this.activeFlow.set('legacy');
    this.authService.login({ email: trimmedEmail, password: this.password }).subscribe({
      next: () => {
        this.password = '';
        this.activeFlow.set(null);
      },
      error: () => {
        // Error message is already stored in authService.error()
      },
    });
  }

  protected async onKeycloakLogin(): Promise<void> {
    this.formError.set(null);
    this.activeFlow.set('keycloak');
    try {
      await this.authService.startKeycloakLogin();
    } catch {
      // Error message is already stored in authService.error()
    }
  }

  protected onLogout(): void {
    this.formError.set(null);
    this.activeFlow.set(null);
    this.authService.logout().subscribe();
  }
}
