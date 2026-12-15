import { Routes } from '@angular/router';
import { authGuard } from '@core/guards/auth.guard';

export const PLANTS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/plant-list/plant-list').then((m) => m.PlantList),
    title: 'Plants',
  },
  {
    path: ':id',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/plant-form/plant-form').then((m) => m.PlantForm),
    title: 'Edit Plant',
  },
];
