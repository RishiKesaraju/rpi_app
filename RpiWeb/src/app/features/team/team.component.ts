import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
import { toErrorMessage } from '../../core/api-error';
import { DueTone, goalTone, initials } from '../../core/goal-view';
import { Employee, Goal } from '../../core/models';
import { RpiApiService } from '../../core/rpi-api.service';
import { SessionService } from '../../core/session.service';
import { HeaderActionsComponent } from '../../shared/header-actions.component';
import { IconComponent } from '../../shared/icon.component';

/** One card on the team page. The goal numbers are `null` until that person's goals have loaded. */
interface TeamMember {
  employee: Employee;
  goalCount: number | null;
  attentionCount: number | null;
  tone: DueTone;
  hasTeam: boolean;
  /** True when this person's goals could not be loaded (for example, they are not your direct report). */
  unavailable: boolean;
}

function summarize(member: TeamMember, goals: Goal[] | null, hasTeam: boolean): TeamMember {
  if (goals === null) {
    return { ...member, hasTeam, unavailable: true };
  }

  const tones = goals.map(goalTone);
  const tone: DueTone = tones.includes('overdue')
    ? 'overdue'
    : tones.includes('soon')
      ? 'soon'
      : tones.includes('on-track')
        ? 'on-track'
        : 'none';

  return {
    ...member,
    goalCount: goals.length,
    attentionCount: tones.filter((t) => t === 'soon' || t === 'overdue').length,
    tone,
    hasTeam
  };
}

/** Manager landing page: the manager's direct reports, with a quick goal summary for each. */
@Component({
  selector: 'app-team',
  imports: [HeaderActionsComponent, IconComponent],
  templateUrl: './team.component.html',
  styleUrl: './team.component.scss'
})
export class TeamComponent implements OnInit {
  private readonly api = inject(RpiApiService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  protected readonly managerId = signal<number | null>(null);
  protected readonly managerEmployee = signal<Employee | null>(null);

  protected readonly members = signal<TeamMember[]>([]);
  protected readonly isBusy = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly userName = computed(() => this.managerEmployee()?.fullName ?? (this.session.currentUser()?.fullName ?? ''));
  protected readonly userInitials = computed(() => {
    const user = this.managerEmployee() ?? this.session.currentUser();
    return user ? initials(user) : '';
  });

  protected readonly reportCount = computed(() => this.members().length);
  protected readonly totalGoals = computed(() =>
    this.members().reduce((sum, member) => sum + (member.goalCount ?? 0), 0)
  );
  protected readonly attentionTotal = computed(() =>
    this.members().reduce((sum, member) => sum + (member.attentionCount ?? 0), 0)
  );
  /** When none of the people's goals can be read, the totals would be misleading, so the tiles show a dash. */
  protected readonly allUnavailable = computed(() => this.members().length > 0 && this.members().every((m) => m.unavailable));
  protected readonly isEmpty = computed(
    () => !this.isBusy() && !this.errorMessage() && this.members().length === 0
  );

  ngOnInit(): void {
    const raw = this.route.snapshot.paramMap.get('employeeId');
    const id = raw === null ? null : Number(raw);
    this.managerId.set(id !== null && Number.isInteger(id) && id > 0 ? id : null);
    if (this.managerId() !== null) {
      this.api.getEmployee(this.managerId()!).subscribe({
        next: (employee) => { this.managerEmployee.set(employee); this.load(); },
        error: (error) => { this.errorMessage.set(toErrorMessage(error)); }
      });
    } else {
      this.load();
    }
  }

  protected load(): void {
    if (this.isBusy()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set(null);

    this.api
      .getMyEmployees(this.managerId() ?? undefined)
      .pipe(
        switchMap((employees) => {
          // Show the people straight away; the goal summaries fill in once they arrive.
          this.members.set(
            employees.map((employee) => ({ employee, goalCount: null, attentionCount: null, tone: 'none' as DueTone, hasTeam: false, unavailable: false }))
          );
          this.isBusy.set(false);

          if (employees.length === 0) {
            return of<{ goals: Goal[] | null; reports: Employee[] }[]>([]);
          }

          return forkJoin(
            employees.map((employee) =>
              forkJoin({
                goals: this.api.getGoalsFor(employee.userId).pipe(catchError(() => of<Goal[] | null>(null))),
                reports: this.api.getMyEmployees(employee.userId).pipe(catchError(() => of<Employee[]>([])))
              })
            )
          );
        })
      )
      .subscribe({
        next: (results) =>
          this.members.update((members) => members.map((member, i) => summarize(member, results[i]?.goals ?? null, (results[i]?.reports?.length ?? 0) > 0))),
        error: (error) => {
          this.errorMessage.set(toErrorMessage(error));
          this.isBusy.set(false);
        }
      });
  }

  protected open(member: TeamMember): void {
    void this.router.navigate(['/team', member.employee.userId]);
  }

  protected openTeam(member: TeamMember): void {
    void this.router.navigate(['/team', member.employee.userId, 'reports']);
  }

  protected myGoals(): void {
    void this.router.navigateByUrl(this.managerId() === null ? '/goals' : `/team/${this.managerId()}`);
  }

  protected initialsOf(member: TeamMember): string {
    return initials(member.employee);
  }

  protected subtitleOf(member: TeamMember): string {
    return [member.employee.jobTitle, member.employee.department].filter(Boolean).join(' · ');
  }
}
