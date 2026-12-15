import { Routes } from '@angular/router';
import { authGuard } from '@core/guards/auth.guard';

export const SEEDS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/seed-list/seed-list').then((m) => m.SeedList),
    title: 'Seeds',
  },
  {
    path: ':id',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/seed-form/seed-form').then((m) => m.SeedForm),
    title: 'Edit Seed',
  },
];
