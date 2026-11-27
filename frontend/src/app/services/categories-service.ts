import { inject, Injectable } from '@angular/core';
import { API_URL } from '../config';
import { Category, NewCategory } from '../interfaces/category';
import { AuthService } from './auth-service';

@Injectable({
  providedIn: 'root'
})
export class CategoriesService {
  authService = inject(AuthService);

  async getByRestaurant(restaurantId: number | string) {
    const res = await fetch(API_URL + '/users/' + restaurantId + '/categories');
    if (!res.ok) return [];
    const resJson: Category[] = await res.json();
    return resJson;
  }

  async getMine() {
    const res = await fetch(API_URL + '/categories/me', {
      headers: this.authService.getHeaders()
    });
    if (!res.ok) return [];
    const resJson: Category[] = await res.json();
    return resJson;
  }

  async create(category: NewCategory) {
    const res = await fetch(API_URL + '/categories', {
      method: 'POST',
      headers: this.authService.getHeaders(),
      body: JSON.stringify(category)
    });
    return res.ok;
  }

  async update(id: number, category: NewCategory) {
    const res = await fetch(API_URL + '/categories/' + id, {
      method: 'PUT',
      headers: this.authService.getHeaders(),
      body: JSON.stringify(category)
    });
    return res.ok;
  }

  async delete(id: number) {
    const res = await fetch(API_URL + '/categories/' + id, {
      method: 'DELETE',
      headers: this.authService.getHeaders()
    });
    return res.ok;
  }
}
