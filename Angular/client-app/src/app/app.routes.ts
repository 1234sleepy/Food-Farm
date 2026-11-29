import { Routes } from '@angular/router';
import { MainComponent } from './features/main/components/main.component';
import { CatalogComponent } from './features/catalog/components/catalog.component';
import { CartComponent } from './features/cart/components/cart.component';
import { AdminPanelComponent } from './features/admin-panel/components/admin-panel.component';
import { authGuard } from './guards/auth.guard';
import { ProductComponent } from './features/product/components/product.component';

import { LoginComponent } from './features/auth/components/login/login.component';

import { LabelsTabComponent } from './features/admin-panel/labels/components/labels-tab/labels-tab.component';
import { ImageTabComponent } from './features/admin-panel/image/components/image-tab/image-tab.component';
import { CharacteristicsTabComponent } from './features/admin-panel/characteristics/components/characteristics-tab/characteristics-tab.component';
import { RegisterUserComponent } from './features/auth/components/register-user/register-user.component';
import { ProfileComponent } from './features/profile/component/profile.component';
import { roleGuardWrapper } from './guards/isAdmin.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'main' },
  { path: 'main', component: MainComponent },
  { path: 'catalog', component: CatalogComponent },
  { path: 'cart', component: CartComponent },
  {
    path: 'profile',
    component: ProfileComponent,
    canActivate: [authGuard],
  },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterUserComponent },
  { path: 'product/:id', component: ProductComponent },

  {
    path: '',
    runGuardsAndResolvers: 'always',
    canActivate: [authGuard, roleGuardWrapper(['Admin'])],
    children: [
      { path: 'admin', redirectTo: 'admin/product' },
      {
        path: 'admin/:tab',
        component: AdminPanelComponent,
      },
      {
        path: 'admin/product/characteristics/:id',
        component: CharacteristicsTabComponent,
      },
      {
        path: 'admin/product/labels/:id',
        component: LabelsTabComponent,
      },
      {
        path: 'admin/image/:id',
        component: ImageTabComponent,
      },
    ],
  },
];
