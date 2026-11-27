import { Routes } from '@angular/router';
import { PublicLayout } from './layouts/public-layout/public-layout';
import { AdminLayout } from './layouts/admin-layout/admin-layout';
import { RestaurantsPage } from './pages/restaurants-page/restaurants-page';
import { MenuPage } from './pages/menu-page/menu-page';
import { ProductDetailPage } from './pages/product-detail-page/product-detail-page';
import { LoginPage } from './pages/login-page/login-page';
import { RegisterPage } from './pages/register-page/register-page';
import { AdminProductsPage } from './pages/admin-products-page/admin-products-page';
import { ProductFormPage } from './pages/product-form-page/product-form-page';
import { AdminCategoriesPage } from './pages/admin-categories-page/admin-categories-page';
import { AccountPage } from './pages/account-page/account-page';
import { onlyPublicGuard } from './guards/only-public-guard';
import { onlyOwnerGuard } from './guards/only-owner-guard';

export const routes: Routes = [
  {
    path: '',
    component: PublicLayout,
    children: [
      { path: '', component: RestaurantsPage },
      { path: 'restaurants/:idRestaurant', component: MenuPage },
      { path: 'products/:idProduct', component: ProductDetailPage },
      { path: 'admin/login', component: LoginPage, canActivate: [onlyPublicGuard] },
      { path: 'admin/register', component: RegisterPage, canActivate: [onlyPublicGuard] }
    ]
  },
  {
    path: 'admin',
    component: AdminLayout,
    canActivateChild: [onlyOwnerGuard],
    children: [
      { path: '', component: AdminProductsPage },
      { path: 'products/new', component: ProductFormPage },
      { path: 'products/:idProduct/edit', component: ProductFormPage },
      { path: 'categories', component: AdminCategoriesPage },
      { path: 'account', component: AccountPage }
    ]
  },
  { path: '**', redirectTo: '' }
];
