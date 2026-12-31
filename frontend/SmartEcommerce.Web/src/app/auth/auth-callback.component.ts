import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-auth-callback',
  template: `
    <section class="card auth-card callback-card">
      <h2>Xác thực Keycloak</h2>
      @if (processing()) {
        <p class="status">Đang hoàn tất đăng nhập với Keycloak...</p>
      } @else if (error(); as message) {
        <p class="status error" role="alert">{{ message }}</p>
        <button type="button" class="btn btn-secondary" (click)="backToLogin()">
          Quay lại trang đăng nhập
        </button>
      }
    </section>
  `,
  styles: [
    `
      .card {
        background: #fff;
        border-radius: 12px;
        padding: 24px;
        box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
      }

      .auth-card {
        max-width: 440px;
        margin: 24px auto;
      }

      .callback-card {
        display: flex;
        flex-direction: column;
        gap: 14px;
      }

      h2 {
        margin: 0;
        font-size: 18px;
      }

      .status {
        margin: 0;
        color: #4b5563;
        font-size: 14px;
      }

      .status.error {
        color: #b91c1c;
      }

      .btn {
        border: none;
        border-radius: 8px;
        padding: 10px 18px;
        font-size: 14px;
        font-weight: 500;
        cursor: pointer;
        align-self: flex-start;
      }

      .btn-secondary {
        background: #e5e7eb;
        color: #111827;
      }
    `,
  ],
})
export class AuthCallbackComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);

  protected readonly processing = signal(true);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    const params = this.route.snapshot.queryParamMap;
    const oauthError = params.get('error');
    const oauthErrorDescription = params.get('error_description');

    if (oauthError) {
      this.error.set(oauthErrorDescription || `Keycloak trả về lỗi: ${oauthError}`);
      this.processing.set(false);
      return;
    }

    const code = params.get('code');
    const state = params.get('state');

    if (!code) {
      this.error.set('Không tìm thấy mã xác thực (code) từ Keycloak.');
      this.processing.set(false);
      return;
    }

    this.authService.completeKeycloakLogin(code, state).subscribe({
      next: () => {
        void this.router.navigateByUrl('/', { replaceUrl: true });
      },
      error: () => {
        this.error.set(this.authService.error() ?? 'Đăng nhập với Keycloak thất bại.');
        this.processing.set(false);
      },
    });
  }

  protected backToLogin(): void {
    this.authService.clearError();
    void this.router.navigateByUrl('/', { replaceUrl: true });
  }
}
