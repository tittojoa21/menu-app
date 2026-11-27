import { Component, inject, input, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Product } from '../../interfaces/product';
import { ProductsService } from '../../services/products-service';

@Component({
  selector: 'app-product-detail-page',
  imports: [RouterLink],
  templateUrl: './product-detail-page.html'
})
export class ProductDetailPage implements OnInit {
  productsService = inject(ProductsService);
  idProduct = input.required<string>();
  product: Product | null = null;

  async ngOnInit() {
    this.product = await this.productsService.getById(this.idProduct());
  }
}
