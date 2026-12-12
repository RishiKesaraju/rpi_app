import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { toErrorMessage } from '../../core/api-error';
import {
  DueTone,
  dateRangeLabel,
  dueLabel,
  formatNumber,
  goalTone,
  initials,
  percentLabel,
  updatedLabel,
  weightLabel
} from '../../core/goal-view';
import { Employee, Goal, GoalStatus } from '../../core/models';
import { calculateAutoStatus, thresholdsForGoal, getGoalThresholds, saveGoalThresholds, clearGoalThresholds, StatusThresholds } from '../../core/status-rules';
import { RpiApiService } from '../../core/rpi-api.service';
import { SessionService } from '../../core/session.service';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog.component';
import { GoalFormComponent } from './goal-form.component';
import { HeaderActionsComponent } from '../../shared/header-actions.component';
import { IconComponent } from '../../shared/icon.component';
import { GoalUpdateFormComponent } from './goal-update-form.component';

@Component({
  selector: 'app-goals',
  imports: [FormsModule, GoalFormComponent, GoalUpdateFormComponent, ConfirmDialogComponent, HeaderActionsComponent, IconComponent],
  templateUrl: './goals.component.html',
  styleUrl: './goals.component.scss'
})
export class GoalsComponent implements OnInit {
  private readonly api = inject(RpiApiService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  /** Set when a manager is viewing a direct report's goals (route /team/:employeeId). */
  protected readonly employeeId = signal<number | null>(null);
  protected readonly employee = signal<Employee | null>(null);
  protected readonly isViewingEmployee = computed(() => this.employeeId() !== null);
  protected readonly isManager = computed(() => this.session.currentUser()?.isManager ?? false);

  protected readonly goals = signal<Goal[]>([]);
  protected readonly isBusy = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  /** `undefined` = form closed, `null` = creating, a goal = editing it. */
  protected readonly editing = signal<Goal | null | undefined>(undefined);
  protected readonly pendingDelete = signal<Goal | null>(null);
  protected readonly deleteError = signal<string | null>(null);

  /** Statuses for the dropdown and the quick status buttons. */
  protected readonly statuses = signal<GoalStatus[]>([]);
  protected readonly thresholdPanelFor = signal<number | null>(null);
  protected readonly customRules = signal<StatusThresholds>({ onTrackMaxBehind: 10, atRiskMaxBehind: 20 });
  /** The goal an "Add update" popup is open for. */
  protected readonly updating = signal<Goal | null>(null);
  protected readonly actionError = signal<string | null>(null);

  /** Whose goals are on screen: the employee being viewed, or the signed-in user. */
  private readonly shownPerson = computed(() => this.employee() ?? this.session.currentUser());

  protected readonly userName = computed(() => this.shownPerson()?.fullName ?? '');
  protected readonly userInitials = computed(() => {
    const person = this.shownPerson();
    return person ? initials(person) : '';
  });
  protected readonly subtitle = computed(() => this.employee()?.jobTitle ?? null);

  protected readonly goalCount = computed(() => this.goals().length);
  protected readonly totalWeight = computed(
    () => `${formatNumber(this.goals().reduce((sum, goal) => sum + (goal.weight ?? 0), 0))}%`
  );
  protected readonly attentionCount = computed(
    () => this.goals().filter((goal) => ['soon', 'overdue'].includes(goalTone(goal))).length
  );
  protected readonly isEmpty = computed(() => !this.isBusy() && !this.errorMessage() && this.goals().length === 0);

  ngOnInit(): void {
    this.loadStatuses();

    const raw = this.route.snapshot.paramMap.get('employeeId');
    if (raw !== null) {
      const id = Number(raw);
      if (!Number.isInteger(id) || id <= 0) {
        this.errorMessage.set('That employee could not be found.');
        return;
      }
      this.employeeId.set(id);
    }

    this.load();
  }

  protected load(): void {
    if (this.isBusy()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set(null);

    const id = this.employeeId();
    if (id === null) {
      this.fetchGoals(this.api.getMyGoals());
      return;
    }

    // Access is checked server-side against the full recursive reporting tree.
    this.api.getEmployee(id).subscribe({
      next: (employee) => {
        this.employee.set(employee);
        this.fetchGoals(this.api.getGoalsFor(id));
      },
      error: (error) => {
        this.errorMessage.set(toErrorMessage(error));
        this.isBusy.set(false);
      }
    });
  }

  private fetchGoals(source: Observable<Goal[]>): void {
    source.subscribe({
      next: (goals) => {
        this.goals.set(goals);
        this.isBusy.set(false);
      },
      error: (error) => {
        this.errorMessage.set(toErrorMessage(error));
        this.isBusy.set(false);
      }
    });
  }

  private loadStatuses(): void {
    this.api.getGoalStatuses().subscribe({
      next: (statuses) => this.statuses.set(statuses),
      // Without statuses the goals still show; the status buttons just have nothing to offer.
      error: () => this.statuses.set([])
    });
  }

  private replaceGoal(updated: Goal): void {
    this.goals.update((goals) => goals.map((g) => (g.goalId === updated.goalId ? updated : g)));
  }

  protected toggleStatusMenu(goal: Goal): void {
    this.actionError.set(null);
    this.thresholdPanelFor.update(open => open === goal.goalId ? null : goal.goalId);
    const custom = getGoalThresholds(goal.goalId);
    this.customRules.set(custom ?? thresholdsForGoal(goal.goalId));
  }

  protected statusInfo(goal: Goal) {
    const rules = this.thresholdPanelFor() === goal.goalId ? this.customRules() : thresholdsForGoal(goal.goalId);
    return calculateAutoStatus(goal, goal.currentStatus?.percentComplete ?? null, rules);
  }

  protected changeCustomThreshold(key: keyof StatusThresholds, value: number | string): void {
    const numeric = Number(value);
    this.customRules.update(rules => ({ ...rules, [key]: numeric }));
  }

  protected saveCustomThresholds(goal: Goal): void {
    const rules = this.customRules();
    if (rules.onTrackMaxBehind < 0 || rules.atRiskMaxBehind <= rules.onTrackMaxBehind || rules.atRiskMaxBehind > 100) {
      this.actionError.set('Goal thresholds must be valid: At Risk must be greater than On Track and no more than 100.');
      return;
    }
    saveGoalThresholds(goal.goalId, rules);
    this.thresholdPanelFor.set(null);
  }

  protected resetGoalThresholds(goal: Goal): void {
    clearGoalThresholds(goal.goalId);
    this.customRules.set(thresholdsForGoal(goal.goalId));
  }

  protected hasCustomThresholds(goal: Goal): boolean { return getGoalThresholds(goal.goalId) !== null; }

  protected openHistory(goal: Goal): void {
    void this.router.navigate(['/goals', goal.goalId, 'updates']);
  }

  protected openUpdate(goal: Goal): void {
    this.actionError.set(null);
    this.updating.set(goal);
  }

  protected onUpdateClosed(updated: Goal | null): void {
    this.updating.set(null);
    if (updated) {
      this.replaceGoal(updated);
    }
  }

  protected barWidth(percent: number): number {
    return Math.min(100, Math.max(0, percent));
  }

  protected add(): void {
    this.editing.set(null);
  }

  protected edit(goal: Goal): void {
    this.editing.set(goal);
  }

  protected onFormClosed(saved: boolean): void {
    this.editing.set(undefined);
    if (saved) {
      this.load();
    }
  }

  protected askDelete(goal: Goal): void {
    this.deleteError.set(null);
    this.pendingDelete.set(goal);
  }

  protected cancelDelete(): void {
    this.pendingDelete.set(null);
  }

  protected confirmDelete(): void {
    const goal = this.pendingDelete();
    if (!goal) {
      return;
    }

    this.pendingDelete.set(null);
    this.api.deleteGoal(goal.goalId).subscribe({
      next: () => this.goals.update((goals) => goals.filter((g) => g.goalId !== goal.goalId)),
      error: (error) =>
        this.deleteError.set(toErrorMessage(error, 'The server could not be reached.'))
    });
  }

  protected goToTeam(): void {
    void this.router.navigateByUrl('/team');
  }

  protected viewEmployeeTeam(): void {
    const id = this.employeeId();
    if (id !== null) void this.router.navigateByUrl(`/team/${id}/reports`);
  }

  protected tone(goal: Goal): DueTone {
    return goalTone(goal);
  }

  protected percentLabel = percentLabel;
  protected updatedLabel = updatedLabel;

  protected dueLabel = dueLabel;
  protected dateRangeLabel = dateRangeLabel;
  protected weightLabel = weightLabel;
}
