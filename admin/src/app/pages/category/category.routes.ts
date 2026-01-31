import { Routes } from '@angular/router';
import { CategoryComponent } from './category.component';
import { CreateUpdateCategoryComponent } from './create-update-category/create-update-category.component';

export const CATEGORY_ROUTES: Routes = [
  { path: '', component: CategoryComponent },
  { path: 'create', component: CreateUpdateCategoryComponent },
  { path: 'edit/:id', component: CreateUpdateCategoryComponent },
];

