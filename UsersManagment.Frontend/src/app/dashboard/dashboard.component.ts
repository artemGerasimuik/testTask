import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-dashboard',
  template: `
    <h2>Dashboard</h2>
    <div>Welcome, {{email}}</div>
    <a *ngIf="isAdmin" routerLink="/admin">Admin Panel</a>
    <br>
    <a routerLink="/change-password">Change Password</a>
    <br>
    <button (click)="logout()">Logout</button>
  `
})
export class DashboardComponent {
  email: string = '';
  isAdmin = false;
  constructor(private auth: AuthService, private router: Router) {
    const payload = this.auth.decodeJwt(this.auth.getToken());
    this.email = payload?.email || '';
    this.isAdmin = (payload?.Role || payload?.role) === 'Admin';
  }
  logout() {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }
}
