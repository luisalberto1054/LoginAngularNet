import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  // Change to your backend URL:
  private base = 'https://localhost:7262';

  login(username: string, password: string) {
    return this.http.post<{message:string, username:string}>(`${this.base}/api/login`, { username, password }, { withCredentials: true });
  }

  me() {
    return this.http.get<{authenticated:boolean, username:string}>(`${this.base}/api/me`, { withCredentials: true });
  }

  logout() {
    return this.http.post<{message:string}>(`${this.base}/api/logout`, {}, { withCredentials: true });
  }
}
