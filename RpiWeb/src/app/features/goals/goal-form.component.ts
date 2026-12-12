import { Component, OnInit, computed, inject, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { toErrorMessage } from '../../core/api-error';
import { formatNumber, toIsoDate } from '../../core/goal-view';
import { FiscalYear, Goal, UpdateGoalInput } from '../../core/models';
import { RpiApiService } from '../../core/rpi-api.service';

function defaultTargetDate(): string {
  const date = new Date();
  date.setMonth(date.getMonth() + 3);
  return toIsoDate(date);
}

/** Popup form to create (no `goal`) or edit (`goal`) a goal. */
@Component({
  selector: 'app-goal-form',
  imports: [FormsModule],
  templateUrl: './goal-form.component.html',
  styleUrl: './goal-form.component.scss'
})
export class GoalFormComponent implements OnInit {
  private readonly api = inject(RpiApiService);

  readonly goal = input<Goal | null>(null);

  /** When a manager adds a goal for a direct report, that employee's user id; otherwise null. */
  readonly employeeUserId = input<number | null>(null);

  /** Emits true when the goal was saved, false when the form was cancelled. */
  readonly closed = output<boolean>();

  protected readonly isEdit = computed(() => this.goal() !== null);
  protected readonly pageTitle = computed(() => (this.isEdit() ? 'Edit goal' : 'New goal'));

  protected title = '';
  protected description = '';
  protected expectedResult = '';
  protected hasStartDate = false;
  protected startDate = toIsoDate(new Date());
  protected hasTargetDate = false;
  protected targetDate = defaultTargetDate();
  protected weightText = '';
  protected fiscalYearId: number | null = null;

  protected readonly fiscalYears = signal<FiscalYear[]>([]);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly isBusy = signal(false);

  ngOnInit(): void {
    const goal = this.goal();
    if (!goal) {
      this.loadFiscalYears();
      return;
    }

    this.title = goal.title;
    this.description = goal.description ?? '';
    this.expectedResult = goal.expectedResult ?? '';
    this.hasStartDate = goal.startDate !== null;
    this.startDate = goal.startDate ?? this.startDate;
    this.hasTargetDate = goal.targetDate !== null;
    this.targetDate = goal.targetDate ?? this.targetDate;
    this.weightText = goal.weight === null ? '' : formatNumber(goal.weight);
  }

  private loadFiscalYears(): void {
    this.api.getFiscalYears().subscribe({
      next: (years) => {
        this.fiscalYears.set(years);
        this.fiscalYearId = years[0]?.fiscalYearId ?? null;
        if (this.fiscalYearId === null) {
          this.errorMessage.set('There is no active fiscal year to add goals to.');
        }
      },
      error: () =>
        this.errorMessage.set('Could not load fiscal years. Check your connection and reopen this form.')
    });
  }

  protected save(): void {
    if (this.isBusy()) {
      return;
    }

    const input = this.buildInput();
    if (typeof input === 'string') {
      this.errorMessage.set(input);
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set(null);

    const existing = this.goal();
    const request = existing
      ? this.api.updateGoal(existing.goalId, input)
      : this.api.createGoal({
          ...input,
          fiscalYearId: this.fiscalYearId!,
          ...(this.employeeUserId() !== null ? { employeeUserId: this.employeeUserId()! } : {})
        });

    request.subscribe({
      next: () => this.closed.emit(true),
      error: (error) => {
        this.errorMessage.set(toErrorMessage(error, 'Could not reach the server. Try again.'));
        this.isBusy.set(false);
      }
    });
  }

  protected cancel(): void {
    this.closed.emit(false);
  }

  /** Returns the request payload, or the validation message to show. */
  private buildInput(): UpdateGoalInput | string {
    const title = this.title.trim();
    if (!title) {
      return 'Please enter a title.';
    }

    if (!this.isEdit() && this.fiscalYearId === null) {
      return 'Please choose a fiscal year.';
    }

    let weight: number | null = null;
    if (this.weightText.trim()) {
      weight = Number(this.weightText.trim().replace(',', '.'));
      if (!Number.isFinite(weight) || weight <= 0 || weight > 100) {
        return 'Weight must be a number between 0 and 100.';
      }
    }

    const start = this.hasStartDate && this.startDate ? this.startDate : null;
    const target = this.hasTargetDate && this.targetDate ? this.targetDate : null;
    if (start && target && start > target) {
      return "The start date can't be after the target date.";
    }

    return {
      title,
      description: this.description.trim() || null,
      expectedResult: this.expectedResult.trim() || null,
      startDate: start,
      targetDate: target,
      weight,
      displayOrder: this.goal()?.displayOrder ?? 0
    };
  }
}
