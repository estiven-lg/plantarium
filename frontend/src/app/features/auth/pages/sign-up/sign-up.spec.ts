import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { AuthResponse } from '@core/api/models';
import { AuthServices } from '@features/auth/services/auth.service';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { SignUp } from './sign-up';

describe('SignUp', () => {
  let component: SignUp;
  let fixture: ComponentFixture<SignUp>;
  let signUpSpy: ReturnType<typeof vi.fn>;
  let router: Router;

  beforeEach(async () => {
    signUpSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [SignUp],
      providers: [
        provideRouter([]),
        {
          provide: AuthServices,
          useValue: {
            signUp: signUpSpy,
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(SignUp);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should validate required fields, email, password length, and password mismatch', () => {
    expect(component.form.invalid).toBe(true);
    expect(component.form.controls.username.hasError('required')).toBe(true);
    expect(component.form.controls.email.hasError('required')).toBe(true);
    expect(component.form.controls.password.hasError('required')).toBe(true);
    expect(component.form.controls.confirmPassword.hasError('required')).toBe(true);

    component.form.setValue({
      username: 'a',
      email: 'invalid-email',
      password: '123',
      confirmPassword: '456',
    });
    expect(component.form.controls.username.hasError('minlength')).toBe(true);
    expect(component.form.controls.email.hasError('email')).toBe(true);
    expect(component.form.controls.password.hasError('minlength')).toBe(true);
    expect(component.form.hasError('passwordMismatch')).toBe(true);

    component.form.setValue({
      username: 'estiven',
      email: 'estiven@plantarium.dev',
      password: 'secret123',
      confirmPassword: 'secret123',
    });
    expect(component.form.valid).toBe(true);
    expect(component.form.hasError('passwordMismatch')).toBe(false);
  });

  it('should not call signUp and should mark controls as touched when form is invalid', () => {
    component.onSubmit();

    expect(signUpSpy).not.toHaveBeenCalled();
    expect(component.form.controls.username.touched).toBe(true);
    expect(component.form.controls.email.touched).toBe(true);
    expect(component.form.controls.password.touched).toBe(true);
    expect(component.form.controls.confirmPassword.touched).toBe(true);
  });

  it('should toggle password and confirmPassword visibility', () => {
    expect(component.showPassword()).toBe(false);
    expect(component.showConfirmPassword()).toBe(false);

    component.togglePasswordVisibility();
    component.toggleConfirmPasswordVisibility();
    expect(component.showPassword()).toBe(true);
    expect(component.showConfirmPassword()).toBe(true);

    component.togglePasswordVisibility();
    component.toggleConfirmPasswordVisibility();
    expect(component.showPassword()).toBe(false);
    expect(component.showConfirmPassword()).toBe(false);
  });

  it('should call authService.signUp and navigate to home on success', () => {
    const mockResponse: AuthResponse = {
      result: {
        accessToken: 'jwt-token',
        user: { id: '1', username: 'estiven', email: 'estiven@plantarium.dev' },
      },
      errors: [],
    };
    signUpSpy.mockReturnValue(of(mockResponse));
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    component.form.setValue({
      username: 'estiven',
      email: 'estiven@plantarium.dev',
      password: 'secret123',
      confirmPassword: 'secret123',
    });
    component.onSubmit();

    expect(signUpSpy).toHaveBeenCalledWith({
      username: 'estiven',
      email: 'estiven@plantarium.dev',
      password: 'secret123',
      confirmPassword: 'secret123',
    });
    expect(component.isSubmitting()).toBe(false);
    expect(component.errorMessage()).toBeNull();
    expect(navigateSpy).toHaveBeenCalledWith(['/']);
  });

  it('should set errorMessage and reset isSubmitting when signUp fails', () => {
    signUpSpy.mockReturnValue(throwError(() => new Error('Bad Request')));
    const navigateSpy = vi.spyOn(router, 'navigate');

    component.form.setValue({
      username: 'estiven',
      email: 'estiven@plantarium.dev',
      password: 'secret123',
      confirmPassword: 'secret123',
    });
    component.onSubmit();

    expect(component.isSubmitting()).toBe(false);
    expect(component.errorMessage()).toBe(
      'No se pudo crear la cuenta. Verifica tus datos e inténtalo de nuevo.',
    );
    expect(navigateSpy).not.toHaveBeenCalled();
  });
});
