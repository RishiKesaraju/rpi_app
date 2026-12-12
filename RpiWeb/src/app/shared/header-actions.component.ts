import { Component, computed, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { initials } from '../core/goal-view';
import { SessionService } from '../core/session.service';
import { IconComponent } from './icon.component';

/**
 * The same three controls on the right of every page header: Settings, Sign out and the user's avatar.
 * Keeping them in one place means every page shows them the same size, in the same order.
 */
@Component({
  selector: 'app-header-actions',
  imports: [IconComponent],
  template: `
    <button type="button" class="hero-icon-btn" [class.active]="onSettings()"
            aria-label="Settings" title="Settings"
            [attr.aria-current]="onSettings() ? 'page' : null" (click)="openSettings()">
      <app-icon name="settings" />
    </button>
    <button type="button" class="hero-icon-btn" aria-label="Sign out" title="Sign out" (click)="signOut()">
      <app-icon name="logout" />
    </button>
    <span class="hero-avatar">{{ avatarInitials() }}</span>
  `,
  // The buttons join the flex row of the header they are placed in.
  styles: `:host { display: contents; }`
})
export class HeaderActionsComponent {
  private readonly router = inject(Router);
  private readonly session = inject(SessionService);

  /** Initials in the avatar. Defaults to the signed-in user; pass another person's when viewing them. */
  readonly initialsText = input<string | null>(null, { alias: 'initials' });

  protected readonly avatarInitials = computed(() => {
    const given = this.initialsText();
    if (given) return given;
    const user = this.session.currentUser();
    return user ? initials(user) : '';
  });

  protected onSettings(): boolean {
    return this.router.url.startsWith('/settings');
  }

  protected openSettings(): void {
    void this.router.navigateByUrl('/settings/status-rules');
  }

  protected signOut(): void {
    this.session.signOut();
    void this.router.navigateByUrl('/login');
  }
}
