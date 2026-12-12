import { Location } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HeaderActionsComponent } from '../../shared/header-actions.component';
import { IconComponent } from '../../shared/icon.component';
import { DEFAULT_STATUS_THRESHOLDS, getOrganizationThresholds, resetOrganizationThresholds, saveOrganizationThresholds, StatusThresholds } from '../../core/status-rules';
@Component({ selector:'app-status-settings', standalone:true, imports:[FormsModule, HeaderActionsComponent, IconComponent], templateUrl:'./status-settings.component.html', styleUrl:'./status-settings.component.scss' })
export class StatusSettingsComponent {
  private readonly location = inject(Location);
  private readonly router = inject(Router);
  protected rules: StatusThresholds = getOrganizationThresholds();

  /** Returns to wherever the user came from (Goals, the Team page...), or to their goals when opened directly. */
  protected back(): void {
    if (window.history.length > 1) {
      this.location.back();
      return;
    }
    void this.router.navigateByUrl('/goals');
  }

  protected saved = signal(false);
  protected error = signal('');
  protected save(): void {
    this.saved.set(false); this.error.set('');
    if (!Number.isFinite(this.rules.onTrackMaxBehind) || !Number.isFinite(this.rules.atRiskMaxBehind) || this.rules.onTrackMaxBehind < 0 || this.rules.atRiskMaxBehind <= this.rules.onTrackMaxBehind || this.rules.atRiskMaxBehind > 100) {
      this.error.set('Thresholds must be between 0 and 100, and the At Risk limit must be greater than the On Track limit.'); return;
    }
    saveOrganizationThresholds(this.rules); this.saved.set(true);
  }
  protected reset(): void { resetOrganizationThresholds(); this.rules = { ...DEFAULT_STATUS_THRESHOLDS }; this.saved.set(false); }
}
