import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { AuthTokenResponse, UserProfile } from './auth.models';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  const mockTokens: AuthTokenResponse = {
    accessToken: 'access-token-123',
    refreshToken: 'refresh-token-456',
    expiresIn: 300,
    refreshExpiresIn: 1800,
    tokenType: 'Bearer',
  };

  const mockProfile: UserProfile = {
    id: 'user-1',
    identityId: 'kc-1',
    email: 'buyer@example.com',
    firstName: 'Minh',
    lastName: 'Do',
    isActive: true,
    roles: ['customer'],
    createdAtUtc: '2026-12-31T00:00:00Z',
    updatedAtUtc: null,
  };

  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();

    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), AuthService],
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
    sessionStorage.clear();
  });

  it('should login via v1 ROPC endpoint and load current user', () => {
    let loadedUser: UserProfile | undefined;

    service
      .login({ email: 'buyer@example.com', password: 'StrongPassword123!' })
      .subscribe((profile) => {
        loadedUser = profile;
      });

    const loginReq = httpMock.expectOne('/api/v1/auth/login');
    expect(loginReq.request.method).toBe('POST');
    expect(loginReq.request.body).toEqual({
      email: 'buyer@example.com',
      password: 'StrongPassword123!',
    });
    loginReq.flush(mockTokens);

    const meReq = httpMock.expectOne('/api/v1/users/me');
    expect(meReq.request.method).toBe('GET');
    meReq.flush(mockProfile);

    expect(loadedUser).toEqual(mockProfile);
    expect(service.isAuthenticated()).toBe(true);
    expect(localStorage.getItem('smartecommerce_access_token')).toBe(mockTokens.accessToken);
  });

  it('should request authorization URL with PKCE params, store state, and navigate', async () => {
    const navigateSpy = vi
      .spyOn(service as unknown as { navigateToExternalUrl: (url: string) => void }, 'navigateToExternalUrl')
      .mockImplementation(() => undefined);

    const startPromise = service.startKeycloakLogin('google');

    const req = await waitForRequest(httpMock, (r) => r.url === '/api/v2/auth/login' && r.method === 'GET');
    expect(req.request.params.get('redirectUri')).toBe(`${window.location.origin}/auth/callback`);
    expect(req.request.params.get('codeChallenge')).toBeTruthy();
    expect(['S256', 'plain']).toContain(req.request.params.get('codeChallengeMethod'));
    expect(req.request.params.get('idpHint')).toBe('google');

    const authUrl = 'https://localhost:8080/realms/smartecommerce/protocol/openid-connect/auth?client_id=test';
    req.flush({
      authorizationUrl: authUrl,
      state: 'state-xyz',
    });

    await startPromise;

    expect(sessionStorage.getItem('smartecommerce_oauth_state')).toBe('state-xyz');
    expect(sessionStorage.getItem('smartecommerce_pkce_verifier')).toBeTruthy();
    expect(sessionStorage.getItem('smartecommerce_oauth_redirect_uri')).toBe(
      `${window.location.origin}/auth/callback`,
    );
    expect(navigateSpy).toHaveBeenCalledWith(authUrl);
  });

  it('should exchange authorization code via v2 endpoint and load current user when state matches', async () => {
    sessionStorage.setItem('smartecommerce_oauth_state', 'expected-state');
    sessionStorage.setItem('smartecommerce_pkce_verifier', 'v'.repeat(64));
    sessionStorage.setItem('smartecommerce_oauth_redirect_uri', 'http://localhost:4200/auth/callback');

    const promise = firstValueFrom(service.completeKeycloakLogin('auth-code-1', 'expected-state'));

    const exchangeReq = httpMock.expectOne('/api/v2/auth/login');
    expect(exchangeReq.request.method).toBe('POST');
    expect(exchangeReq.request.body).toEqual({
      code: 'auth-code-1',
      redirectUri: 'http://localhost:4200/auth/callback',
      codeVerifier: 'v'.repeat(64),
    });
    exchangeReq.flush(mockTokens);

    const meReq = httpMock.expectOne('/api/v1/users/me');
    expect(meReq.request.method).toBe('GET');
    meReq.flush(mockProfile);

    const user = await promise;
    expect(user).toEqual(mockProfile);
    expect(service.isAuthenticated()).toBe(true);
    expect(sessionStorage.getItem('smartecommerce_oauth_state')).toBeNull();
    expect(sessionStorage.getItem('smartecommerce_pkce_verifier')).toBeNull();
  });

  it('should reject authorization code exchange when OAuth state mismatches', async () => {
    sessionStorage.setItem('smartecommerce_oauth_state', 'expected-state');
    sessionStorage.setItem('smartecommerce_pkce_verifier', 'v'.repeat(64));

    await expect(
      firstValueFrom(service.completeKeycloakLogin('auth-code-1', 'tampered-state')),
    ).rejects.toThrow('OAuth state mismatch');

    httpMock.expectNone('/api/v2/auth/login');
    expect(service.error()).toContain('state không khớp');
  });
});

async function waitForRequest(
  httpMock: HttpTestingController,
  predicate: Parameters<HttpTestingController['match']>[0],
) {
  for (let i = 0; i < 20; i++) {
    const matches = httpMock.match(predicate);
    if (matches.length > 0) {
      return matches[0];
    }
    await new Promise((resolve) => setTimeout(resolve, 10));
  }
  throw new Error('Timed out waiting for matching HTTP request');
}
