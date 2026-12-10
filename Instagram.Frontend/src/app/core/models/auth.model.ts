export interface RegisterRequest {
  userName: string;
  fullName: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  emailOrUserName: string;
  password: string;
}

export interface AuthResponse {
  userId: string;
  userName: string;
  email: string;
  accessToken: string;
  expiresAt: string;
}