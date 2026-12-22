import { Component, inject, input, output, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { ButtonDirective } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { AuthService } from '../../../../core/auth/services/auth.service';
import { BackendStatusService } from '../../../../core/services/backend-status.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [ReactiveFormsModule, ButtonDirective, InputTextModule, MessageModule],
  templateUrl: './login-page.html',
  styleUrl: './login-page.css',
})
export class LoginPageComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  protected readonly backendStatus = inject(BackendStatusService);

  readonly showGuestOption = input<boolean>(true);
  readonly authenticated = output<void>();

  readonly submitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  submit(): void {
    this.errorMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { email, password } = this.form.getRawValue();
    this.submitting.set(true);

    this.authService
      .login(email.trim(), password)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: () => {
          this.form.reset({ email: '', password: '' });
          this.authenticated.emit();
        },
        error: (err: unknown) => {
          this.errorMessage.set(this.extractErrorMessage(err, 'Invalid email or password.'));
        },
      });
  }

  continueAsGuest(): void {
    this.errorMessage.set(null);
    this.submitting.set(true);

    this.authService
      .loginAsGuest()
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: () => {
          this.authenticated.emit();
        },
        error: (err: unknown) => {
          this.errorMessage.set(this.extractErrorMessage(err, 'Could not start guest session.'));
        },
      });
  }

  private extractErrorMessage(err: unknown, fallback: string): string {
    if (err instanceof HttpErrorResponse) {
      if (typeof err.error?.message === 'string' && err.error.message.trim()) {
        return err.error.message;
      }
      if (err.status === 401) {
        return 'Invalid credentials.';
      }
      if (err.status === 0) {
        return 'Cannot reach the API server.';
      }
    }
    return fallback;
  }
}