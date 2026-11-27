import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth-service';
import { confirmAction } from '../../utils/modals';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './admin-layout.html'
})
export class AdminLayout {
  authService = inject(AuthService);

  async logout() {
    const confirmed = await confirmAction('Cerrar sesión', '¿Querés cerrar sesión?', 'Cerrar sesión');
    if (confirmed) {
      this.authService.logout();
    }
  }
}
