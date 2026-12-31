import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

const PUBLIC_AUTH_PATHS = [
  '/api/v1/auth/login',
  '/api/v1/auth/logout',
  '/api/v2/auth/login',
  '/api/v2/auth/logout',
  '/api/v1/users/register',
];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const isPublicAuthRequest = PUBLIC_AUTH_PATHS.some((path) => req.url.startsWith(path));
  if (isPublicAuthRequest) {
    return next(req);
  }

  const token = inject(AuthService).accessToken();
  if (!token) {
    return next(req);
  }

  return next(
    req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    }),
  );
};
