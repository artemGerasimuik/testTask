import { Injectable } from '@angular/core';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class UserService {
  constructor(private auth: AuthService) {}

  getAllUsers(): Promise<any[]> {
    const token = this.auth.getToken();
    return fetch('/api/users', { headers: { 'Authorization': `Bearer ${token}` } })
      .then(res => this.handleResponse(res));
  }

  createUser(email: string, password: string): Promise<any> {
    const token = this.auth.getToken();
    return fetch('/api/users', {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({ email, password, confirmPassword: password })
    }).then(res => this.handleResponse(res));
  }

  changePassword(oldPassword: string, newPassword: string): Promise<any> {
    const token = this.auth.getToken();
    return fetch('/api/users/change-password', {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({ oldPassword, newPassword })
    }).then(res => this.handleResponse(res));
  }

  adminResetPassword(userId: string, newPassword: string): Promise<any> {
    const token = this.auth.getToken();
    return fetch(`/api/users/${userId}/reset-password`, {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({ newPassword })
    }).then(res => this.handleResponse(res));
  }

  private handleResponse(res: Response): Promise<any> {
    if (!res.ok) return res.text().then(text => { throw new Error(text); });
    return res.json();
  }
}
