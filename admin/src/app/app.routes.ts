import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: '/product' },
  { path: 'product', loadChildren: () => import('./pages/product/product.routes').then(m => m.PRODUCT_ROUTES) },
  { path: 'category', loadChildren: () => import('./pages/category/category.routes').then(m => m.CATEGORY_ROUTES) }
];
