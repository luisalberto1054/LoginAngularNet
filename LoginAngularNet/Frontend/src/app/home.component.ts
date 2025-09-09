import { Component, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from './auth.service';

@Component({
  standalone: true,
  selector: 'app-home',
  imports: [CommonModule],
  template: `
    <div class="card">
      <h2>Inicio</h2>
      <div *ngIf="loading">Cargando sesión...</div>
      <div *ngIf="!loading && authenticated; else notAuth">
        <p class="ok">Sesión válida ✅</p>
        <p>Bienvenido, <strong>{{username}}</strong></p>
        <button (click)="onLogout()">Cerrar sesión</button>
      </div>
      <ng-template #notAuth>
        <p class="error">No has iniciado sesión.</p>
        <p>Ve a <a href="/login">Login</a></p>
      </ng-template>
    </div>
  `
})
export class HomeComponent {
  private auth = inject(AuthService);

  loading = true;
  authenticated = false;
  username = '';

  constructor() {
    this.refresh();
  }

  refresh() {
    this.loading = true;
    this.auth.me().subscribe({
      next: (res) => {
        this.authenticated = res.authenticated;
        this.username = res.username;
        this.loading = false;
      },
      error: () => {
        this.authenticated = false;
        this.username = '';
        this.loading = false;
      }
    });
  }

  onLogout() {
    this.auth.logout().subscribe({
      next: () => this.refresh()
    });
  }
}
