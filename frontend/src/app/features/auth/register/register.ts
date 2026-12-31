import { Component, inject } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService, RegisterRequest } from '../../../core/services/auth';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.scss',
})
export class Register {

  private fb = inject(FormBuilder);
  private authService = inject(AuthService);

  isSubmitting = false;
  errorMessage = '';
  successMessage = '';

  registerForm = this.fb.group(
    {
      fullName: ['', [Validators.required, Validators.maxLength(100)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]]
    },
    {
      validators: this.passwordMatchValidator
    }
  );

  private passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;

    if (!confirmPassword) {
      return null;
    }

    return password === confirmPassword ? null : { passwordMismatch: true };
  }

  onSubmit(): void {
    this.registerForm.markAllAsTouched();

    if (this.registerForm.invalid) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.isSubmitting = true;

    const formValue = this.registerForm.getRawValue();

    const request: RegisterRequest = {
      fullName: formValue.fullName!,
      email: formValue.email!,
      password: formValue.password!
    };

    this.authService.register(request).subscribe({
      next: () => {
        this.successMessage = 'Registration successful! Please log in.';
        this.registerForm.reset();
        this.isSubmitting = false;
      },
      error: () => {
        this.errorMessage = 'Registration failed. Please check your details and try again.';
        this.isSubmitting = false;
      }
    });
  }
}
