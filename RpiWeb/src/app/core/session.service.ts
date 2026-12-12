import { Injectable, computed, signal } from '@angular/core';
import { LoginUser } from './models';

const STORAGE_KEY = 'rpi.currentUser';

/** Holds the signed-in user for the tab (survives a page refresh, not a closed tab). */
@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly user = signal<LoginUser | null>(this.restore());

  readonly currentUser = this.user.asReadonly();
  readonly isSignedIn = computed(() => this.user() !== null);

  signIn(user: LoginUser): void {
    this.user.set(user);
    this.persist(user);
  }

  signOut(): void {
    this.user.set(null);
    this.persist(null);
  }

  private restore(): LoginUser | null {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEY);
      return raw ? (JSON.parse(raw) as LoginUser) : null;
    } catch {
      return null;
    }
  }

  private persist(user: LoginUser | null): void {
    try {
      if (user) {
        sessionStorage.setItem(STORAGE_KEY, JSON.stringify(user));
      } else {
        sessionStorage.removeItem(STORAGE_KEY);
      }
    } catch {
      // Storage unavailable; the session simply won't survive a refresh.
    }
  }
}
