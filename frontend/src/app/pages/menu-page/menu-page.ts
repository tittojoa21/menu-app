import { Component, inject, input, OnInit } from '@angular/core';
import { Restaurant } from '../../interfaces/restaurant';
import { Category } from '../../interfaces/category';
import { Product } from '../../interfaces/product';
import { RestaurantsService } from '../../services/restaurants-service';
import { CategoriesService } from '../../services/categories-service';
import { ProductsService } from '../../services/products-service';
import { ProductCard } from '../../components/product-card/product-card';

@Component({
  selector: 'app-menu-page',
  imports: [ProductCard],
  templateUrl: './menu-page.html'
})
export class MenuPage implements OnInit {
  restaurantsService = inject(RestaurantsService);
  categoriesService = inject(CategoriesService);
  productsService = inject(ProductsService);

  idRestaurant = input.required<string>();
  restaurant: Restaurant | null = null;
  categories: Category[] = [];
  products: Product[] = [];
  selectedCategory: Category | null = null;

  async ngOnInit() {
    this.restaurant = await this.restaurantsService.getById(this.idRestaurant());
    this.categories = await this.categoriesService.getByRestaurant(this.idRestaurant());
    await this.loadProducts();
  }

  async selectCategory(category: Category | null) {
    this.selectedCategory = category;
    await this.loadProducts();
  }

  async loadProducts() {
    const categoryId = this.selectedCategory ? this.selectedCategory.id : null;
    this.products = await this.productsService.getByRestaurant(this.idRestaurant(), categoryId);
  }
}
