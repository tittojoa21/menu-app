import { inject, Injectable } from '@angular/core';
import { API_URL } from '../config';
import { Restaurant, UpdateRestaurant } from '../interfaces/restaurant';
import { AuthService } from './auth-service';

@Injectable({
  providedIn: 'root'
})
export class RestaurantsService {
  authService = inject(AuthService);

  async getAll() {
    const res = await fetch(API_URL + '/users');
    if (!res.ok) return [];
    const resJson: Restaurant[] = await res.json();
    return resJson;
  }

  async getById(id: number | string) {
    const res = await fetch(API_URL + '/users/' + id);
    if (!res.ok) return null;
    const resJson: Restaurant = await res.json();
    return resJson;
  }

  async getMe() {
    const res = await fetch(API_URL + '/users/me', {
      headers: this.authService.getHeaders()
    });
    if (!res.ok) return null;
    const resJson: Restaurant = await res.json();
    return resJson;
  }

  async updateMe(data: UpdateRestaurant) {
    const res = await fetch(API_URL + '/users/me', {
      method: 'PUT',
      headers: this.authService.getHeaders(),
      body: JSON.stringify(data)
    });
    return res.ok;
  }

  async deleteMe() {
    const res = await fetch(API_URL + '/users/me', {
      method: 'DELETE',
      headers: this.authService.getHeaders()
    });
    return res.ok;
  }
}
