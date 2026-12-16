import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthResponse } from '@core/api/models';
import { AuthServices } from '@features/auth/services/auth.service';
import {
  AlertCircle,
  ArrowRight,
  Eye,
  EyeOff,
  Lock,
  LucideAngularModule,
  Mail,
  Sprout,
} from 'lucide-angular';

@Component({
  selector: 'app-sign-in',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LucideAngularModule],
  templateUrl: './sign-in.html',
})
export class SignIn {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly authService = inject(AuthServices);
  private router = inject(Router);

  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly showPassword = signal(false);

  readonly SproutIcon = Sprout;
  readonly MailIcon = Mail;
  readonly LockIcon = Lock;
  readonly EyeIcon = Eye;
  readonly EyeOffIcon = EyeOff;
  readonly ArrowRightIcon = ArrowRight;
  readonly AlertCircleIcon = AlertCircle;

  readonly form = this.fb.group({
    email: ['admin@plantarium.local', [Validators.required, Validators.email]],
    password: ['Plantarium123', [Validators.required, Validators.minLength(6)]],
  });

  togglePasswordVisibility(): void {
    this.showPassword.update((visible) => !visible);
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const credentials = this.form.getRawValue();
    console.log('Sign in payload:', credentials);

    this.authService.signIn(credentials).subscribe({
      next: (user: AuthResponse) => {
        console.log('Login successful:', user);
        this.isSubmitting.set(false);
        this.router.navigate(['/']);
        // Handle successful login, e.g., navigate to a different page
      },
      error: (error) => {
        console.error('Login failed:', error);
        this.isSubmitting.set(false);
        this.errorMessage.set('Login failed. Please check your credentials and try again.');
      },
    });
  }
}
