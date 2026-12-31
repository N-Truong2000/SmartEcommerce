import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';

describe('App', () => {
  beforeEach(async () => {
    localStorage.clear();
    sessionStorage.clear();

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter(routes)],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render title', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('SmartEcommerce');
  });

  it('should render both Keycloak v2 login and legacy v1 login form when unauthenticated', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;

    const keycloakCard = compiled.querySelector('[data-testid="keycloak-login-card"]');
    const legacyCard = compiled.querySelector('[data-testid="legacy-login-card"]');

    expect(keycloakCard).toBeTruthy();
    expect(keycloakCard?.textContent).toContain('v2 • Stable');
    expect(keycloakCard?.textContent).toContain('Đăng nhập bằng Keycloak');

    expect(legacyCard).toBeTruthy();
    expect(legacyCard?.textContent).toContain('v1 • Deprecated');
    expect(legacyCard?.querySelector('input#email')).toBeTruthy();
    expect(legacyCard?.querySelector('input#password')).toBeTruthy();
  });
});
