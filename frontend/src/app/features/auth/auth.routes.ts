import { Routes } from '@angular/router';

export const AUTH_ROUTES: Routes = [
  {
    path: 'sign-in',
    loadComponent: () => import('./pages/sign-in/sign-in').then((m) => m.SignIn),
    title: 'inicio de sesión',
    data: {
      header: false,
      sidebar: false,
      footer: false,
    },
  },
  {
    path: 'sign-up',
    loadComponent: () => import('./pages/sign-up/sign-up').then((m) => m.SignUp),
    title: 'registro',
    data: {
      header: false,
      sidebar: false,
      footer: false,
    },
  },
];
