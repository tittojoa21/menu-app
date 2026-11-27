import { Component, inject, input, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NewProduct } from '../../interfaces/product';
import { Category } from '../../interfaces/category';
import { ProductsService } from '../../services/products-service';
import { CategoriesService } from '../../services/categories-service';
import { Toast } from '../../utils/modals';

@Component({
  selector: 'app-product-form-page',
  imports: [FormsModule],
  templateUrl: './product-form-page.html'
})
export class ProductFormPage implements OnInit {
  productsService = inject(ProductsService);
  categoriesService = inject(CategoriesService);
  router = inject(Router);

  idProduct = input<string>();
  categories: Category[] = [];
  error = false;

  product: NewProduct = {
    name: '',
    description: '',
    price: 0,
    imageUrl: '',
    featured: false,
    categoryId: 0
  };

  async ngOnInit() {
    this.categories = await this.categoriesService.getMine();

    if (this.idProduct()) {
      const existing = await this.productsService.getById(this.idProduct()!);
      if (existing) {
        this.product = {
          name: existing.name,
          description: existing.description,
          price: existing.price,
          imageUrl: existing.imageUrl,
          featured: existing.featured,
          categoryId: existing.categoryId
        };
      }
    }
  }

  async save() {
    let ok;
    if (this.idProduct()) {
      ok = await this.productsService.update(this.idProduct()!, this.product);
    } else {
      ok = await this.productsService.create(this.product);
    }

    if (!ok) {
      this.error = true;
      return;
    }
    Toast.fire({ icon: 'success', title: 'Producto guardado' });
    this.router.navigate(['/admin']);
  }
}
