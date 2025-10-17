import { Component, OnInit } from '@angular/core';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { UserService } from '../user.service';

@Component({
  selector: 'app-admin-panel',
  standalone: true,
  imports: [NgFor, NgIf, FormsModule, RouterLink],
  template: `
    <h2>Admin Panel</h2>
    <div *ngIf="error" style="color: red">{{error}}</div>
    <div *ngIf="success" style="color: green">{{success}}</div>
    <h3>All users</h3>
    <ul>
      <li *ngFor="let user of users">
        {{user.email}} (id: {{user.id}})
        <form (ngSubmit)="resetPassword(user.id)">
          <input [(ngModel)]="resetPwMap[user.id]" name="pw{{user.id}}" placeholder="New password">
          <button type="submit">Reset Password</button>
        </form>
      </li>
    </ul>
    <h3>Create new user</h3>
    <form (ngSubmit)="createUser()">
      <label>Email: <input [(ngModel)]="newEmail" name="newEmail"></label>
      <label>Password: <input [(ngModel)]="newPassword" name="newPassword"></label>
      <button type="submit">Create</button>
    </form>
    <a routerLink="/dashboard">Back to dashboard</a>
  `
})
export class AdminPanelComponent implements OnInit {
  users: any[] = [];
  newEmail = '';
  newPassword = '';
  error = '';
  success = '';
  resetPwMap: {[key:string]: string} = {};

  constructor(private userService: UserService) {}

  ngOnInit() { this.loadUsers(); }
  loadUsers() {
    this.userService.getAllUsers()
      .then(users => { this.users = users; this.error = ''; })
      .catch(err => this.error = err.message || 'Failed to load users');
  }
  createUser() {
    this.error = this.success = '';
    this.userService.createUser(this.newEmail, this.newPassword)
      .then(() => { this.success = 'User created'; this.newEmail = ''; this.newPassword = ''; this.loadUsers(); })
      .catch(err => this.error = err.message || 'Failed to create user');
  }
  resetPassword(userId: string) {
    this.error = this.success = '';
    const pw = this.resetPwMap[userId];
    if (!pw) { this.error = 'Enter new password'; return false; }
    this.userService.adminResetPassword(userId, pw)
      .then(() => { this.success = 'Password reset'; this.resetPwMap[userId] = ''; })
      .catch(err => this.error = err.message || 'Failed to reset password');
    return false;
  }
}
