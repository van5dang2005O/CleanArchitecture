export interface AuthResult {
  userId: string;
  username: string;
  email: string;
  accessToken: string;
  refreshToken: string;
  expiresInSeconds: number;
  roles: string[];
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}
