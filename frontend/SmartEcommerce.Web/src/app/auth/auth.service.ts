import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import {
  Observable,
  catchError,
  finalize,
  firstValueFrom,
  of,
  switchMap,
  tap,
  throwError,
} from 'rxjs';
import {
  AuthTokenResponse,
  AuthorizationCodeLoginRequest,
  AuthorizationUrlResponse,
  LoginRequest,
  UserProfile,
} from './auth.models';
import { generateCodeChallenge, generateCodeVerifier } from './pkce';

const ACCESS_TOKEN_KEY = 'smartecommerce_access_token';
const REFRESH_TOKEN_KEY = 'smartecommerce_refresh_token';
const PKCE_VERIFIER_KEY = 'smartecommerce_pkce_verifier';
const OAUTH_STATE_KEY = 'smartecommerce_oauth_state';
const OAUTH_REDIRECT_URI_KEY = 'smartecommerce_oauth_redirect_uri';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);

  private readonly _user = signal<UserProfile | null>(null);
  private readonly _accessToken = signal<string | null>(this.readStorage(ACCESS_TOKEN_KEY));
  private readonly _refreshToken = signal<string | null>(this.readStorage(REFRESH_TOKEN_KEY));
  private readonly _loading = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly user = this._user.asReadonly();
  readonly accessToken = this._accessToken.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();
  readonly isAuthenticated = computed(() => Boolean(this._accessToken()));

  constructor() {
    if (this._accessToken()) {
      this.loadCurrentUser().subscribe({
        error: () => this.clearSession(),
      });
    }
  }

  login(credentials: LoginRequest): Observable<UserProfile> {
    this._loading.set(true);
    this._error.set(null);

    return this.http.post<AuthTokenResponse>('/api/v1/auth/login', credentials).pipe(
      tap((tokens) => this.saveTokens(tokens)),
      switchMap(() => this.loadCurrentUser()),
      catchError((err: HttpErrorResponse) => {
        this.clearSession();
        const message = this.extractErrorMessage(
          err,
          'Đăng nhập thất bại. Vui lòng kiểm tra email và mật khẩu.',
        );
        this._error.set(message);
        return throwError(() => err);
      }),
      finalize(() => this._loading.set(false)),
    );
  }

  async startKeycloakLogin(idpHint?: string): Promise<void> {
    this._loading.set(true);
    this._error.set(null);

    try {
      const redirectUri = this.getCallbackRedirectUri();
      const codeVerifier = generateCodeVerifier();
      const { challenge, method } = await generateCodeChallenge(codeVerifier);

      let params = new HttpParams()
        .set('redirectUri', redirectUri)
        .set('codeChallenge', challenge)
        .set('codeChallengeMethod', method);

      if (idpHint?.trim()) {
        params = params.set('idpHint', idpHint.trim());
      }

      const response = await firstValueFrom(
        this.http.get<AuthorizationUrlResponse>('/api/v2/auth/login', { params }),
      );

      this.writeSessionStorage(PKCE_VERIFIER_KEY, codeVerifier);
      this.writeSessionStorage(OAUTH_STATE_KEY, response.state);
      this.writeSessionStorage(OAUTH_REDIRECT_URI_KEY, redirectUri);

      this.navigateToExternalUrl(response.authorizationUrl);
    } catch (err) {
      this.clearPkceSession();
      const message =
        err instanceof HttpErrorResponse
          ? this.extractErrorMessage(err, 'Không thể khởi tạo đăng nhập với Keycloak.')
          : 'Không thể khởi tạo đăng nhập với Keycloak.';
      this._error.set(message);
      this._loading.set(false);
      throw err;
    }
  }

  completeKeycloakLogin(code: string, returnedState: string | null): Observable<UserProfile> {
    this._loading.set(true);
    this._error.set(null);

    const expectedState = this.readSessionStorage(OAUTH_STATE_KEY);
    const codeVerifier = this.readSessionStorage(PKCE_VERIFIER_KEY);
    const redirectUri = this.readSessionStorage(OAUTH_REDIRECT_URI_KEY) ?? this.getCallbackRedirectUri();

    this.clearPkceSession();

    if (expectedState && returnedState !== expectedState) {
      this._error.set('Phiên đăng nhập không hợp lệ (state không khớp). Vui lòng thử lại.');
      this._loading.set(false);
      return throwError(() => new Error('OAuth state mismatch'));
    }

    const payload: AuthorizationCodeLoginRequest = {
      code,
      redirectUri,
      codeVerifier,
    };

    return this.http.post<AuthTokenResponse>('/api/v2/auth/login', payload).pipe(
      tap((tokens) => this.saveTokens(tokens)),
      switchMap(() => this.loadCurrentUser()),
      catchError((err: HttpErrorResponse) => {
        this.clearSession();
        const message = this.extractErrorMessage(
          err,
          'Không thể hoàn tất đăng nhập với Keycloak. Mã xác thực có thể đã hết hạn.',
        );
        this._error.set(message);
        return throwError(() => err);
      }),
      finalize(() => this._loading.set(false)),
    );
  }

  logout(): Observable<void> {
    const refreshToken = this._refreshToken();
    this._loading.set(true);
    this._error.set(null);

    const request$ = refreshToken
      ? this.http.post<void>('/api/v2/auth/logout', { refreshToken }).pipe(
          catchError(() => of(undefined)),
        )
      : of(undefined);

    return request$.pipe(
      tap(() => this.clearSession()),
      finalize(() => this._loading.set(false)),
    );
  }

  loadCurrentUser(): Observable<UserProfile> {
    return this.http.get<UserProfile>('/api/v1/users/me').pipe(
      tap((profile) => this._user.set(profile)),
    );
  }

  clearError(): void {
    this._error.set(null);
  }

  protected navigateToExternalUrl(url: string): void {
    window.location.assign(url);
  }

  private getCallbackRedirectUri(): string {
    return typeof window !== 'undefined' ? `${window.location.origin}/auth/callback` : '';
  }

  private saveTokens(tokens: AuthTokenResponse): void {
    this._accessToken.set(tokens.accessToken);
    this._refreshToken.set(tokens.refreshToken);
    this.writeStorage(ACCESS_TOKEN_KEY, tokens.accessToken);
    this.writeStorage(REFRESH_TOKEN_KEY, tokens.refreshToken);
  }

  private clearSession(): void {
    this._accessToken.set(null);
    this._refreshToken.set(null);
    this._user.set(null);
    this.removeStorage(ACCESS_TOKEN_KEY);
    this.removeStorage(REFRESH_TOKEN_KEY);
  }

  private clearPkceSession(): void {
    this.removeSessionStorage(PKCE_VERIFIER_KEY);
    this.removeSessionStorage(OAUTH_STATE_KEY);
    this.removeSessionStorage(OAUTH_REDIRECT_URI_KEY);
  }

  private extractErrorMessage(err: HttpErrorResponse, fallback: string): string {
    if (err.error && typeof err.error === 'object' && 'detail' in err.error && typeof err.error.detail === 'string') {
      return err.error.detail;
    }
    return fallback;
  }

  private readStorage(key: string): string | null {
    return typeof localStorage !== 'undefined' ? localStorage.getItem(key) : null;
  }

  private writeStorage(key: string, value: string): void {
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(key, value);
    }
  }

  private removeStorage(key: string): void {
    if (typeof localStorage !== 'undefined') {
      localStorage.removeItem(key);
    }
  }

  private readSessionStorage(key: string): string | null {
    return typeof sessionStorage !== 'undefined' ? sessionStorage.getItem(key) : null;
  }

  private writeSessionStorage(key: string, value: string): void {
    if (typeof sessionStorage !== 'undefined') {
      sessionStorage.setItem(key, value);
    }
  }

  private removeSessionStorage(key: string): void {
    if (typeof sessionStorage !== 'undefined') {
      sessionStorage.removeItem(key);
    }
  }
}
