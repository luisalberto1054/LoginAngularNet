import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, CommonModule],
  template: `
  <nav style="padding: .5rem 1rem; background:#111827; color:white;">
    <a routerLink="/" style="color:white; text-decoration:none; margin-right:1rem;">Inicio</a>
    <a routerLink="/login" style="color:white; text-decoration:none;">Login</a>
  </nav>
  <router-outlet></router-outlet>
  `
})
export class AppComponent { }
