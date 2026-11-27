import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Restaurant } from '../../interfaces/restaurant';
import { RestaurantsService } from '../../services/restaurants-service';

@Component({
  selector: 'app-restaurants-page',
  imports: [RouterLink],
  templateUrl: './restaurants-page.html'
})
export class RestaurantsPage implements OnInit {
  restaurantsService = inject(RestaurantsService);
  restaurants: Restaurant[] = [];
  loading = true;

  async ngOnInit() {
    this.restaurants = await this.restaurantsService.getAll();
    this.loading = false;
  }
}
