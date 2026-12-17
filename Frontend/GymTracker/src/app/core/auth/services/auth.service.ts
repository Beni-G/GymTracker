import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { AuthSession } from '../models/auth.models';

const STORAGE_KEY = 'gymtracker.auth.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  private readonly sessionState = signal<AuthSession | null>(this.readStoredSession());
  private readonly loginDialogVisibleState = signal(false);

  readonly session = this.sessionState.asReadonly();
  readonly loginDialogVisible = this.loginDialogVisibleState.asReadonly();
  readonly isAuthenticated = computed(() => {
    const current = this.sessionState();
    if (!current?.token) {
      return false;
    }

    const expiryMs = Date.parse(current.expiresAt);
    return Number.isNaN(expiryMs) || expiryMs > Date.now();
  });

  openLoginDialog(): void {
    this.loginDialogVisibleState.set(true);
  }

  closeLoginDialog(): void {
    this.loginDialogVisibleState.set(false);
  }

  setLoginDialogVisible(visible: boolean): void {
    this.loginDialogVisibleState.set(visible);
  }

  getToken(): string | null {
    return this.isAuthenticated() ? this.sessionState()!.token : null;
  }

  login(email: string, password: string) {
    return this.http
      .post<AuthSession>(`${this.apiBaseUrl}/auth/login`, { email, password })
      .pipe(tap((res) => this.setSession(res)));
  }

  loginAsGuest() {
    return this.http
      .post<AuthSession>(`${this.apiBaseUrl}/auth/guest`, {})
      .pipe(tap((res) => this.setSession(res)));
  }

  logout(): void {
    this.sessionState.set(null);
    localStorage.removeItem(STORAGE_KEY);
  }

  private setSession(session: AuthSession): void {
    this.sessionState.set(session);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
  }

  private readStoredSession(): AuthSession | null {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) {
      return null;
    }

    try {
      const parsed = JSON.parse(raw) as AuthSession;
      if (!parsed?.token) {
        return null;
      }

      const expiryMs = Date.parse(parsed.expiresAt);
      if (!Number.isNaN(expiryMs) && expiryMs <= Date.now()) {
        localStorage.removeItem(STORAGE_KEY);
        return null;
      }

      return parsed;
    } catch {
      localStorage.removeItem(STORAGE_KEY);
      return null;
    }
  }
}