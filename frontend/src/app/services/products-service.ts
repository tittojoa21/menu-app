import { inject, Injectable } from '@angular/core';
import { API_URL } from '../config';
import { NewProduct, Product } from '../interfaces/product';
import { AuthService } from './auth-service';

@Injectable({
  providedIn: 'root'
})
export class ProductsService {
  authService = inject(AuthService);

  async getByRestaurant(restaurantId: number | string, categoryId: number | null) {
    let url = API_URL + '/users/' + restaurantId + '/products';
    if (categoryId) url += '?categoryId=' + categoryId;
    const res = await fetch(url);
    if (!res.ok) return [];
    const resJson: Product[] = await res.json();
    return resJson;
  }

  async getById(id: number | string) {
    const res = await fetch(API_URL + '/products/' + id);
    if (!res.ok) return null;
    const resJson: Product = await res.json();
    return resJson;
  }

  async getMine() {
    const res = await fetch(API_URL + '/products/me', {
      headers: this.authService.getHeaders()
    });
    if (!res.ok) return [];
    const resJson: Product[] = await res.json();
    return resJson;
  }

  async create(product: NewProduct) {
    const res = await fetch(API_URL + '/products', {
      method: 'POST',
      headers: this.authService.getHeaders(),
      body: JSON.stringify(product)
    });
    return res.ok;
  }

  async update(id: number | string, product: NewProduct) {
    const res = await fetch(API_URL + '/products/' + id, {
      method: 'PUT',
      headers: this.authService.getHeaders(),
      body: JSON.stringify(product)
    });
    return res.ok;
  }

  async delete(id: number) {
    const res = await fetch(API_URL + '/products/' + id, {
      method: 'DELETE',
      headers: this.authService.getHeaders()
    });
    return res.ok;
  }

  async setDiscount(id: number, discount: number) {
    const res = await fetch(API_URL + '/products/' + id + '/discount', {
      method: 'PUT',
      headers: this.authService.getHeaders(),
      body: JSON.stringify({ discount })
    });
    return res.ok;
  }

  async setHappyHour(id: number, hasHappyHour: boolean) {
    const res = await fetch(API_URL + '/products/' + id + '/happy-hour', {
      method: 'PUT',
      headers: this.authService.getHeaders(),
      body: JSON.stringify({ hasHappyHour })
    });
    return res.ok;
  }

  async increasePrices(percentage: number) {
    const res = await fetch(API_URL + '/products/me/prices', {
      method: 'PUT',
      headers: this.authService.getHeaders(),
      body: JSON.stringify({ percentage })
    });
    return res.ok;
  }
}
