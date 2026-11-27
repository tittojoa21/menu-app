import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Product } from '../../interfaces/product';
import { ProductsService } from '../../services/products-service';
import { confirmAction, Toast } from '../../utils/modals';

@Component({
  selector: 'app-admin-products-page',
  imports: [FormsModule, RouterLink],
  templateUrl: './admin-products-page.html'
})
export class AdminProductsPage implements OnInit {
  productsService = inject(ProductsService);
  products: Product[] = [];
  percentage = 10;

  async ngOnInit() {
    await this.loadProducts();
  }

  async loadProducts() {
    this.products = await this.productsService.getMine();
  }

  async saveDiscount(product: Product) {
    const ok = await this.productsService.setDiscount(product.id, product.discount);
    if (ok) {
      Toast.fire({ icon: 'success', title: 'Descuento actualizado' });
    } else {
      Toast.fire({ icon: 'error', title: 'El descuento debe estar entre 0 y 100' });
    }
    await this.loadProducts();
  }

  async toggleHappyHour(product: Product) {
    await this.productsService.setHappyHour(product.id, !product.hasHappyHour);
    await this.loadProducts();
  }

  async increasePrices() {
    const confirmed = await confirmAction(
      'Aumentar precios',
      'Se van a aumentar todos los precios un ' + this.percentage + '%.',
      'Aumentar'
    );
    if (!confirmed) return;

    const ok = await this.productsService.increasePrices(this.percentage);
    if (ok) {
      Toast.fire({ icon: 'success', title: 'Precios actualizados' });
    } else {
      Toast.fire({ icon: 'error', title: 'Porcentaje inválido' });
    }
    await this.loadProducts();
  }

  async deleteProduct(product: Product) {
    const confirmed = await confirmAction('Borrar producto', '¿Borrar ' + product.name + '?', 'Borrar');
    if (!confirmed) return;

    await this.productsService.delete(product.id);
    Toast.fire({ icon: 'success', title: 'Producto borrado' });
    await this.loadProducts();
  }
}
