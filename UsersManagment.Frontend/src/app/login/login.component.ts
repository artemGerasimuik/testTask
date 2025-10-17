import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <h2>Login</h2>
    <form (ngSubmit)="submit()">
      <label>Email: <input name="email" [(ngModel)]="email"></label><br>
      <label>Password: <input name="password" type="password" [(ngModel)]="password"></label><br>
      <button type="submit">Login</button>
      <div *ngIf="error" style="color:red">{{error}}</div>
    </form>
  `
})
export class LoginComponent {
  email = '';
  password = '';
  error = '';
  constructor(private auth: AuthService, private router: Router) {}

  submit() {
    this.error = '';
    this.auth.login(this.email, this.password)
      .then(() => this.router.navigateByUrl('/dashboard'))
      .catch(e => this.error = 'Login failed: ' + (e?.message || e));
  }
}
