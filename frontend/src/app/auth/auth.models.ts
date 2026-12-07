export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAt: string;
  username: string;
  role: Role;
}

export type Role = 'Admin' | 'User';
