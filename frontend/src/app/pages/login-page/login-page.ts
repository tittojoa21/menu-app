import { Component, inject } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth-service';

@Component({
  selector: 'app-login-page',
  imports: [FormsModule, RouterLink],
  templateUrl: './login-page.html'
})
export class LoginPage {
  authService = inject(AuthService);
  router = inject(Router);
  errorLogin = false;
  loading = false;

  async login(form: NgForm) {
    this.errorLogin = false;
    this.loading = true;
    const ok = await this.authService.login(form.value);
    this.loading = false;
    if (ok) {
      this.router.navigate(['/admin']);
      return;
    }
    this.errorLogin = true;
  }
}
