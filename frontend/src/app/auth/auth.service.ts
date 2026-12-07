import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { API_URL } from '../api.config';
import { LoginResponse, Role } from './auth.models';

interface Session {
  accessToken: string;
  expiresAt: number;
  username: string;
  role: Role;
}

const STORAGE_KEY = 'patient-registry.session';
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly loginUrl = `${API_URL}/auth/login`;

  private readonly session = signal<Session | null>(null);
  private expiryTimer?: ReturnType<typeof setTimeout>;

  readonly isAuthenticated = computed(() => this.session() !== null);
  readonly username = computed(() => this.session()?.username ?? null);
  readonly role = computed(() => this.session()?.role ?? null);
  constructor() {
    this.restoreSession();
  }

  login(username: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(this.loginUrl, { username, password }).pipe(
      tap((response) =>
        this.setSession({
          accessToken: response.accessToken,
          expiresAt: Date.parse(response.expiresAt),
          username: response.username,
          role: response.role,
        }),
      ),
    );
  }

  logout(returnUrl?: string): void {
    this.setSession(null);
    this.router.navigate(['/login'], returnUrl ? { queryParams: { returnUrl } } : {});
  }

  getToken(): string | null {
    const session = this.session();
    if (!session || session.expiresAt <= Date.now()) {
      return null;
    }
    return session.accessToken;
  }

  isLoginRequest(url: string): boolean {
    return url === this.loginUrl;
  }

  private restoreSession(): void {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEY);
      const stored = raw ? (JSON.parse(raw) as Session) : null;
      this.setSession(stored && stored.expiresAt > Date.now() ? stored : null);
    } catch {
      this.setSession(null);
    }
  }

  private setSession(session: Session | null): void {
    clearTimeout(this.expiryTimer);
    this.session.set(session);

    if (!session) {
      sessionStorage.removeItem(STORAGE_KEY);
      return;
    }

    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    this.expiryTimer = setTimeout(
      () => this.logout(this.router.url),
      session.expiresAt - Date.now(),
    );
  }
}
