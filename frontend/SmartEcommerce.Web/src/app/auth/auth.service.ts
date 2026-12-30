import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, finalize, of, switchMap, tap, throwError } from 'rxjs';
import { AuthTokenResponse, LoginRequest, UserProfile } from './auth.models';

const ACCESS_TOKEN_KEY = 'smartecommerce_access_token';
const REFRESH_TOKEN_KEY = 'smartecommerce_refresh_token';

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
        const message = this.extractErrorMessage(err, 'Đăng nhập thất bại. Vui lòng kiểm tra email và mật khẩu.');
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
      ? this.http.post<void>('/api/v1/auth/logout', { refreshToken }).pipe(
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
}
