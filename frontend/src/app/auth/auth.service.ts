import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { LoginResponse } from './auth.models';
import { Observable, tap } from 'rxjs';

const TOKEN_KEY = 'patient-registry-token';
const EXPIRY_KEY = 'patient-registry-token-expiry';
@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly loginUrl = 'https://localhost:5000/api/auth/login';

  private token = signal<string | null>(localStorage.getItem(TOKEN_KEY));
  readonly isAuthenticated = computed(() => !!this.token() && !this.isExpired());

  getToken() {
    return this.isExpired() ? null : this.token();
  }

  login(username: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(this.loginUrl, { username, password }).pipe(
      tap((response) => {
        this.token.set(response.accessToken);
        localStorage.setItem(TOKEN_KEY, response.accessToken);
        localStorage.setItem(EXPIRY_KEY, response.expiresAt);
      }),
    );
  }

  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(EXPIRY_KEY);
    this.token.set(null);
    this.router.navigate(['/login']);
  }

  private isExpired() {
    const expiry = localStorage.getItem(EXPIRY_KEY);
    return !expiry || new Date(expiry) < new Date();
  }
}
