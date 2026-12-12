import { Component, OnInit, inject, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { toErrorMessage } from '../../core/api-error';
import { formatNumber } from '../../core/goal-view';
import { Goal, GoalStatus } from '../../core/models';
import { RpiApiService } from '../../core/rpi-api.service';
import { calculateAutoStatus, statusIdForAuto } from '../../core/status-rules';

/** Popup to record a progress update on a goal without opening the goal's edit form. */
@Component({
  selector: 'app-goal-update-form',
  imports: [FormsModule],
  templateUrl: './goal-update-form.component.html',
  styleUrl: './goal-update-form.component.scss'
})
export class GoalUpdateFormComponent implements OnInit {
  private readonly api = inject(RpiApiService);

  readonly goal = input.required<Goal>();
  readonly statuses = input<GoalStatus[]>([]);

  /** Emits the goal with its new status when saved, or null when cancelled. */
  readonly closed = output<Goal | null>();

  protected goalStatusId: number | null = null;
  protected percentText = '';
  protected progress = '';
  protected issues = '';
  protected nextSteps = '';

  protected readonly errorMessage = signal<string | null>(null);
  protected readonly isBusy = signal(false);

  ngOnInit(): void {
    const current = this.goal().currentStatus;
    this.goalStatusId = current?.goalStatusId ?? this.statuses()[0]?.goalStatusId ?? null;
    this.percentText = current?.percentComplete == null ? '' : formatNumber(current.percentComplete);

    if (this.statuses().length === 0) {
      this.errorMessage.set('The statuses could not be loaded. Close this window and try again.');
    }
  }

  protected progressValue(): number | null {
    if (!this.percentText.trim()) return this.goal().currentStatus?.percentComplete ?? null;
    const value = Number(this.percentText.trim().replace(',', '.').replace('%', ''));
    return Number.isFinite(value) && value >= 0 && value <= 100 ? value : null;
  }
  protected preview() { return calculateAutoStatus(this.goal(), this.progressValue()); }
  protected onPercentChanged(value: string): void { this.percentText = value; const calculated = this.preview(); this.goalStatusId = statusIdForAuto(calculated.status, this.statuses()); }

  protected save(): void {
    if (this.isBusy()) {
      return;
    }


    let percentComplete: number | null = null;
    if (!this.percentText.trim()) { this.errorMessage.set('Enter the current progress percentage so RPI can calculate status.'); return; }
    if (this.percentText.trim()) {
      percentComplete = Number(this.percentText.trim().replace(',', '.').replace('%', ''));
      if (!Number.isFinite(percentComplete) || percentComplete < 0 || percentComplete > 100) {
        this.errorMessage.set('Progress must be a number between 0 and 100.');
        return;
      }
    }

    const automatic = calculateAutoStatus(this.goal(), percentComplete);
    this.goalStatusId = statusIdForAuto(automatic.status, this.statuses());
    if (this.goalStatusId === null) { this.errorMessage.set('Could not determine a status from the available status records.'); return; }

    this.isBusy.set(true);
    this.errorMessage.set(null);

    this.api
      .addGoalUpdate(this.goal().goalId, {
        goalStatusId: this.goalStatusId,
        percentComplete,
        progress: this.progress.trim() || null,
        issues: this.issues.trim() || null,
        nextSteps: this.nextSteps.trim() || null
      })
      .subscribe({
        next: (updated) => this.closed.emit(updated),
        error: (error) => {
          this.errorMessage.set(toErrorMessage(error, 'Could not reach the server. Try again.'));
          this.isBusy.set(false);
        }
      });
  }

  protected cancel(): void {
    this.closed.emit(null);
  }
}
