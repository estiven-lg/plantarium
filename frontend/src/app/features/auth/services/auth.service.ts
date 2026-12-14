import { computed, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService as OrvalSeedsApi } from '@core/api/endpoints/auth/auth.service';
import { LoginRequest, RegisterRequest } from '@core/api/models';
import { AuthResponse } from '@core/api/models/authResponse';
import { UserDto } from '@core/api/models/userDto';

import { Observable, tap } from 'rxjs';

export type User = UserDto;

const TOKEN_KEY = 'auth_token';
const USER_KEY = 'auth_user';

@Injectable({ providedIn: 'root' })
export class AuthServices {
  private api = inject(OrvalSeedsApi);
  private router = inject(Router);

  private _token = signal<string | null>(localStorage.getItem(TOKEN_KEY));
  private _user = signal<User | null>(this.loadUser());

  readonly token = this._token.asReadonly();
  readonly user = this._user.asReadonly();
  readonly isLoggedIn = computed(() => !!this._token());

  readonly isLoggedOut = computed(() => !this._token());

  signIn(login: LoginRequest): Observable<AuthResponse> {
    return this.api.postApiAuthSignIn(login).pipe(tap((res: AuthResponse) => this.setSession(res)));
  }

  signUp(auth: RegisterRequest): Observable<AuthResponse> {
    return this.api.postApiAuthSignUp(auth).pipe(tap((res: AuthResponse) => this.setSession(res)));
  }

  me(): Observable<User> {
    return this.api.getApiAuthMe();
  }

  logout() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this._token.set(null);
    this._user.set(null);
    this.router.navigate(['/sign-in']);
  }

  private setSession(res: AuthResponse) {
    localStorage.setItem(TOKEN_KEY, res.result?.accessToken || '');
    localStorage.setItem(USER_KEY, JSON.stringify(res.result?.user || null));
    this._token.set(res.result?.accessToken || null);
    this._user.set(res.result?.user || null);
  }

  private loadUser(): User | null {
    const userJson = localStorage.getItem(USER_KEY);
    return userJson ? JSON.parse(userJson) : null;
  }
}
