import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthServices } from '@features/auth/services/auth.service';
import {
  AlertCircle,
  ArrowRight,
  Eye,
  EyeOff,
  Leaf,
  Lock,
  LucideAngularModule,
  Mail,
  User,
} from 'lucide-angular';

function passwordsMatchValidator(control: AbstractControl): ValidationErrors | null {
  const password = control.get('password')?.value;
  const confirmPassword = control.get('confirmPassword')?.value;
  return password === confirmPassword ? null : { passwordMismatch: true };
}

@Component({
  selector: 'app-sign-up',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LucideAngularModule],
  templateUrl: './sign-up.html',
})
export class SignUp {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly authService = inject(AuthServices);
  private router = inject(Router);

  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly LeafIcon = Leaf;
  readonly UserIcon = User;
  readonly MailIcon = Mail;
  readonly LockIcon = Lock;
  readonly EyeIcon = Eye;
  readonly EyeOffIcon = EyeOff;
  readonly ArrowRightIcon = ArrowRight;
  readonly AlertCircleIcon = AlertCircle;

  readonly form = this.fb.group(
    {
      username: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', [Validators.required]],
    },
    { validators: passwordsMatchValidator },
  );

  togglePasswordVisibility(): void {
    this.showPassword.update((visible) => !visible);
  }

  toggleConfirmPasswordVisibility(): void {
    this.showConfirmPassword.update((visible) => !visible);
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    const payload = this.form.getRawValue();
    console.log('Sign up payload:', payload);

    this.authService.signUp(payload).subscribe({
      next: (user) => {
        console.log('Sign up successful:', user);
        this.isSubmitting.set(false);
        this.router.navigate(['/']);
        // Handle successful sign-up, e.g., navigate to a different page
      },
      error: (error) => {
        console.error('Sign up failed:', error);
        this.isSubmitting.set(false);
        this.errorMessage.set(
          'No se pudo crear la cuenta. Verifica tus datos e inténtalo de nuevo.',
        );
      },
    });
  }
}
