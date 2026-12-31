export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthorizationUrlResponse {
  authorizationUrl: string;
  state: string;
}

export interface AuthorizationCodeLoginRequest {
  code: string;
  redirectUri: string;
  codeVerifier?: string | null;
}

export interface LogoutRequest {
  refreshToken: string;
}

export interface AuthTokenResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  refreshExpiresIn: number;
  tokenType: string;
}

export interface UserProfile {
  id: string;
  identityId: string;
  email: string;
  firstName: string;
  lastName: string;
  isActive: boolean;
  roles: string[];
  createdAtUtc: string;
  updatedAtUtc: string | null;
}
