import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { AuthResponse } from '@core/api/models';
import { AuthServices } from '@features/auth/services/auth.service';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { SignIn } from './sign-in';

describe('SignIn', () => {
  let component: SignIn;
  let fixture: ComponentFixture<SignIn>;
  let signInSpy: ReturnType<typeof vi.fn>;
  let router: Router;

  beforeEach(async () => {
    signInSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [SignIn],
      providers: [
        provideRouter([]),
        {
          provide: AuthServices,
          useValue: {
            signIn: signInSpy,
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(SignIn);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should validate email and password fields', () => {
    component.form.setValue({ email: '', password: '' });
    expect(component.form.invalid).toBe(true);
    expect(component.form.controls.email.hasError('required')).toBe(true);
    expect(component.form.controls.password.hasError('required')).toBe(true);

    component.form.setValue({ email: 'not-an-email', password: '123' });
    expect(component.form.controls.email.hasError('email')).toBe(true);
    expect(component.form.controls.password.hasError('minlength')).toBe(true);

    component.form.setValue({ email: 'user@plantarium.dev', password: 'secret123' });
    expect(component.form.valid).toBe(true);
  });

  it('should not call signIn and should mark controls as touched when form is invalid', () => {
    component.form.setValue({ email: '', password: '' });

    component.onSubmit();

    expect(signInSpy).not.toHaveBeenCalled();
    expect(component.form.controls.email.touched).toBe(true);
    expect(component.form.controls.password.touched).toBe(true);
  });

  it('should toggle password visibility', () => {
    expect(component.showPassword()).toBe(false);

    component.togglePasswordVisibility();
    expect(component.showPassword()).toBe(true);

    component.togglePasswordVisibility();
    expect(component.showPassword()).toBe(false);
  });

  it('should call authService.signIn and navigate to home on success', () => {
    const mockResponse: AuthResponse = {
      result: {
        accessToken: 'jwt-token',
        user: { id: '1', username: 'admin', email: 'admin@plantarium.local' },
      },
      errors: [],
    };
    signInSpy.mockReturnValue(of(mockResponse));
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    component.form.setValue({
      email: 'admin@plantarium.local',
      password: 'Plantarium123',
    });
    component.onSubmit();

    expect(signInSpy).toHaveBeenCalledWith({
      email: 'admin@plantarium.local',
      password: 'Plantarium123',
    });
    expect(component.isSubmitting()).toBe(false);
    expect(component.errorMessage()).toBeNull();
    expect(navigateSpy).toHaveBeenCalledWith(['/']);
  });

  it('should set errorMessage and reset isSubmitting when signIn fails', () => {
    signInSpy.mockReturnValue(throwError(() => new Error('Unauthorized')));
    const navigateSpy = vi.spyOn(router, 'navigate');

    component.form.setValue({
      email: 'admin@plantarium.local',
      password: 'wrong-password',
    });
    component.onSubmit();

    expect(component.isSubmitting()).toBe(false);
    expect(component.errorMessage()).toBe(
      'Login failed. Please check your credentials and try again.',
    );
    expect(navigateSpy).not.toHaveBeenCalled();
  });
});
