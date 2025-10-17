import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { UserService } from '../user.service';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <h2>Change Password</h2>
    <form (ngSubmit)="submit()">
      <label>Old Password: <input type="password" name="oldPassword" [(ngModel)]="oldPassword"></label><br>
      <label>New Password: <input type="password" name="newPassword" [(ngModel)]="newPassword"></label><br>
      <button type="submit">Change Password</button>
      <div *ngIf="error" style="color:red">{{error}}</div>
      <div *ngIf="success" style="color:green">{{success}}</div>
    </form>
    <a routerLink="/dashboard">Back</a>
  `
})
export class ChangePasswordComponent {
  oldPassword = '';
  newPassword = '';
  error = '';
  success = '';
  constructor(private userService: UserService) {}

  submit() {
    this.error = this.success = '';
    this.userService.changePassword(this.oldPassword, this.newPassword)
      .then(() => { this.success = 'Password changed'; this.oldPassword = this.newPassword = ''; })
      .catch(e => this.error = e.message || 'Error changing password');
  }
}
