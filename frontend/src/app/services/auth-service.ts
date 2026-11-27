import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { API_URL } from '../config';
import { LoginData } from '../interfaces/auth';
import { RegisterData } from '../interfaces/restaurant';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  router = inject(Router);
  token: string | null = localStorage.getItem('token');

  async login(loginData: LoginData) {
    const res = await fetch(API_URL + '/authentication/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(loginData)
    });
    if (!res.ok) return false;
    const resJson: { token: string } = await res.json();
    this.token = resJson.token;
    localStorage.setItem('token', this.token);
    return true;
  }

  async register(registerData: RegisterData) {
    const res = await fetch(API_URL + '/users', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(registerData)
    });
    return res.ok;
  }

  logout() {
    localStorage.removeItem('token');
    this.token = null;
    this.router.navigate(['/']);
  }

  isLoggedIn() {
    if (!this.token) return false;
    const payload = JSON.parse(atob(this.token.split('.')[1]));
    return payload.exp * 1000 > Date.now();
  }

  getHeaders() {
    return {
      'Content-Type': 'application/json',
      Authorization: 'Bearer ' + this.token
    };
  }
}
