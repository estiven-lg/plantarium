import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthServices } from '@features/auth/services/auth.service';

export const authGuard: CanActivateFn = () => {
  const authService = inject(AuthServices);
  const router = inject(Router);

  return authService.isLoggedIn() ? true : router.createUrlTree(['/auth/sign-in']);
};
