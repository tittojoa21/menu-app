import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth-service';
import { RegisterData } from '../../interfaces/restaurant';

@Component({
  selector: 'app-register-page',
  imports: [FormsModule, RouterLink],
  templateUrl: './register-page.html'
})
export class RegisterPage {
  authService = inject(AuthService);
  router = inject(Router);
  errorRegister = false;
  loading = false;

  data: RegisterData = {
    restaurantName: '',
    email: '',
    password: '',
    firstName: '',
    lastName: '',
    address: '',
    phoneNumber: '',
    imageUrl: null
  };

  async register() {
    this.errorRegister = false;
    this.loading = true;
    const ok = await this.authService.register(this.data);
    if (ok) {
      await this.authService.login({ email: this.data.email, password: this.data.password });
      this.loading = false;
      this.router.navigate(['/admin']);
      return;
    }
    this.loading = false;
    this.errorRegister = true;
  }
}
