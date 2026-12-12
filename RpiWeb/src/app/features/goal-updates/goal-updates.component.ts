import { Location } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { toErrorMessage } from '../../core/api-error';
import { percentLabel, statusTone, updateWhen } from '../../core/goal-view';
import { Goal, GoalStatus, GoalUpdate } from '../../core/models';
import { RpiApiService } from '../../core/rpi-api.service';
import { SessionService } from '../../core/session.service';
import { HeaderActionsComponent } from '../../shared/header-actions.component';
import { IconComponent } from '../../shared/icon.component';
import { GoalUpdateFormComponent } from '../goals/goal-update-form.component';

/** The full update history of one goal, newest first. Opened from the "Updated ..." link on a goal card. */
@Component({
  selector: 'app-goal-updates',
  imports: [GoalUpdateFormComponent, HeaderActionsComponent, IconComponent],
  templateUrl: './goal-updates.component.html',
  styleUrl: './goal-updates.component.scss'
})
export class GoalUpdatesComponent implements OnInit {
  private readonly api = inject(RpiApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly location = inject(Location);
  private readonly session = inject(SessionService);

  protected readonly goal = signal<Goal | null>(null);
  protected readonly updates = signal<GoalUpdate[]>([]);
  protected readonly statuses = signal<GoalStatus[]>([]);
  protected readonly isBusy = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly showForm = signal(false);

  protected readonly countLabel = computed(() => {
    const count = this.updates().length;
    return `${count} ${count === 1 ? 'update' : 'updates'} · newest first`;
  });

  private goalId = 0;

  protected statusTone = statusTone;
  protected percentLabel = percentLabel;
  protected updateWhen = updateWhen;

  ngOnInit(): void {
    this.goalId = Number(this.route.snapshot.paramMap.get('goalId'));
    if (!Number.isInteger(this.goalId) || this.goalId <= 0) {
      this.errorMessage.set('That goal could not be found.');
      return;
    }

    this.api.getGoalStatuses().subscribe({
      next: (statuses) => this.statuses.set(statuses),
      error: () => this.statuses.set([])
    });

    this.load();
  }

  protected load(): void {
    if (this.isBusy() || this.goalId <= 0) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set(null);

    forkJoin({
      goal: this.api.getGoal(this.goalId),
      updates: this.api.getGoalUpdates(this.goalId)
    }).subscribe({
      next: ({ goal, updates }) => {
        this.goal.set(goal);
        this.updates.set(updates);
        this.isBusy.set(false);
      },
      error: (error) => {
        this.errorMessage.set(toErrorMessage(error));
        this.isBusy.set(false);
      }
    });
  }

  protected back(): void {
    // Go back to wherever the user came from (their goals, or an employee's goals for a manager).
    if (window.history.length > 1) {
      this.location.back();
      return;
    }

    void this.router.navigateByUrl(this.session.currentUser()?.isManager ? '/team' : '/goals');
  }

  protected openForm(): void {
    this.showForm.set(true);
  }

  protected onFormClosed(updated: Goal | null): void {
    this.showForm.set(false);
    if (updated) {
      this.load();
    }
  }
}
