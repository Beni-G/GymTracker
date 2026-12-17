export interface AuthSession {
  token: string;
  expiresAt: string;
  email?: string;
  displayName?: string;
  role?: string;
  isGuest?: boolean;
}