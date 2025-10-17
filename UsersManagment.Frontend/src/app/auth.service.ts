import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private tokenKey = 'jwt_token';

  login(email: string, password: string): Promise<boolean> {
    return fetch('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password })
    })
    .then(async res => {
      if (!res.ok) throw new Error(await res.text());
      const data = await res.json();
      localStorage.setItem(this.tokenKey, data.token);
      return true;
    });
  }

  logout() {
    localStorage.removeItem(this.tokenKey);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  decodeJwt(token: string | null): any {
    if (!token) return null;
    const payload = token.split('.')[1];
    const json = atob(payload.replace(/-/g, '+').replace(/_/g, '/'));
    try { return JSON.parse(json); } catch { return null; }
  }

  getRole(): string | null {
    const payload = this.decodeJwt(this.getToken());
    return (payload?.Role || payload?.role || null);
  }

  getUserId(): string | null {
    const payload = this.decodeJwt(this.getToken());
    return (payload?.Id || payload?.id || null);
  }
}
