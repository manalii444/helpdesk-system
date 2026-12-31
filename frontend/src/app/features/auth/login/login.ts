import { Component, inject, ChangeDetectorRef } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService, LoginRequest } from '../../../core/services/auth';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {

  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private cdr = inject(ChangeDetectorRef);

  isSubmitting = false;
  errorMessage = '';
  successMessage = '';

  loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  onSubmit(): void {
    this.loginForm.markAllAsTouched();

    if (this.loginForm.invalid) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';
    this.isSubmitting = true;

    const formValue = this.loginForm.getRawValue();

    const request: LoginRequest = {
      email: formValue.email!,
      password: formValue.password!
    };

    this.authService.login(request).subscribe({
      next: (response) => {
        this.successMessage = `Welcome, ${response.fullName}!`;
        this.isSubmitting = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Login failed. Please check your email and password.';
        this.isSubmitting = false;
        this.cdr.detectChanges();
      }
    });
  }
}
