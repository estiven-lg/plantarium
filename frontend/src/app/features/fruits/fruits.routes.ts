import { Routes } from '@angular/router';
import { authGuard } from '@core/guards/auth.guard';

export const FRUITS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/fruit-list/fruit-list').then((m) => m.FruitList),
    title: 'Fruits',
  },
  {
    path: ':id',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/fruit-form/fruit-form').then((m) => m.FruitForm),
    title: 'Edit Fruit',
  },
];
