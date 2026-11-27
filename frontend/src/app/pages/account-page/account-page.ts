import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { UpdateRestaurant } from '../../interfaces/restaurant';
import { RestaurantsService } from '../../services/restaurants-service';
import { AuthService } from '../../services/auth-service';
import { confirmAction, Toast } from '../../utils/modals';

@Component({
  selector: 'app-account-page',
  imports: [FormsModule],
  templateUrl: './account-page.html'
})
export class AccountPage implements OnInit {
  restaurantsService = inject(RestaurantsService);
  authService = inject(AuthService);
  email = '';

  data: UpdateRestaurant = {
    restaurantName: '',
    firstName: '',
    lastName: '',
    address: '',
    phoneNumber: '',
    imageUrl: null
  };

  async ngOnInit() {
    const me = await this.restaurantsService.getMe();
    if (me) {
      this.email = me.email;
      this.data = {
        restaurantName: me.restaurantName,
        firstName: me.firstName,
        lastName: me.lastName,
        address: me.address,
        phoneNumber: me.phoneNumber,
        imageUrl: me.imageUrl
      };
    }
  }

  async save() {
    const ok = await this.restaurantsService.updateMe(this.data);
    if (ok) {
      Toast.fire({ icon: 'success', title: 'Datos guardados' });
    } else {
      Toast.fire({ icon: 'error', title: 'No se pudieron guardar los datos' });
    }
  }

  async deleteAccount() {
    const confirmed = await confirmAction(
      'Borrar cuenta',
      'Se borran también tus categorías y productos. No se puede deshacer.',
      'Borrar mi cuenta'
    );
    if (!confirmed) return;

    const ok = await this.restaurantsService.deleteMe();
    if (ok) this.authService.logout();
  }
}
