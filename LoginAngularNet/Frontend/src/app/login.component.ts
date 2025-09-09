import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  standalone: true,
  selector: 'app-login',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card">
      <h2>Iniciar sesión</h2>
      <label>Usuario
        <input [(ngModel)]="username" placeholder="Usuario" />
      </label>
      <label>Contraseña
        <input [(ngModel)]="password" type="password" placeholder="Contraseña" />
      </label>
      <button (click)="onLogin()">Entrar</button>
      <div class="error" *ngIf="error">{{error}}</div>
    </div>
  `
})
export class LoginComponent {
  private auth = inject(AuthService);
  private router = inject(Router);
  username = '';
  password = '';
  error = '';

  onLogin() {
    this.error = '';
    this.auth.login(this.username, this.password).subscribe({
      next: () => this.router.navigateByUrl('/'),
      error: (err) => this.error = err?.error?.message ?? 'Error de autenticación'
    });
  }
}
