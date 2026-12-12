import { Component, inject, isDevMode, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { toErrorMessage } from '../../core/api-error';
import { initials } from '../../core/goal-view';
import { LoginUser } from '../../core/models';
import { RpiApiService } from '../../core/rpi-api.service';
import { SessionService } from '../../core/session.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private readonly api = inject(RpiApiService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  // ---- email and password sign-in
  protected email = '';
  protected password = '';
  protected readonly signInBusy = signal(false);
  protected readonly signInError = signal<string | null>(null);

  // ---- development picker (pick a user, no password). Only offered while running `npm start`.
  protected readonly devMode = isDevMode();
  protected readonly showDevPicker = signal(false);
  protected readonly users = signal<LoginUser[]>([]);
  protected readonly isBusy = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected signIn(): void {
    if (this.signInBusy()) {
      return;
    }

    const email = this.email.trim();
    if (!email || !this.password) {
      this.signInError.set('Enter your email and password.');
      return;
    }

    this.signInBusy.set(true);
    this.signInError.set(null);

    this.api.login(email, this.password).subscribe({
      next: (user) => {
        this.password = '';
        this.signInBusy.set(false);
        this.select(user);
      },
      error: (error) => {
        this.password = '';
        this.signInError.set(toErrorMessage(error, 'Could not reach the server. Try again.'));
        this.signInBusy.set(false);
      }
    });
  }

  protected toggleDevPicker(): void {
    this.showDevPicker.update((open) => !open);
    if (this.showDevPicker() && this.users().length === 0) {
      this.load();
    }
  }

  protected load(): void {
    if (this.isBusy()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set(null);

    this.api.getLoginUsers().subscribe({
      next: (users) => {
        this.users.set(users);
        this.isBusy.set(false);
      },
      error: (error) => {
        this.errorMessage.set(toErrorMessage(error));
        this.isBusy.set(false);
      }
    });
  }

  protected select(user: LoginUser): void {
    this.session.signIn(user);
    void this.router.navigateByUrl(user.isManager ? '/team' : '/goals');
  }

  protected initialsOf(user: LoginUser): string {
    return initials(user);
  }

  protected roleLabel(user: LoginUser): string {
    return user.isManager ? 'Manager' : 'Employee';
  }
}
