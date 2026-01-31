import { Routes } from '@angular/router';
import { ProductComponent } from './product.component';
import { CreateUpdateProductComponent } from './create-update-product/create-update-product.component';

export const PRODUCT_ROUTES: Routes = [
  { path: '', component: ProductComponent },
  { path: 'create', component: CreateUpdateProductComponent },
  { path: 'edit/:id', component: CreateUpdateProductComponent },
];

