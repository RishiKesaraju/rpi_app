import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  AddGoalUpdateInput,
  CreateGoalInput,
  Employee,
  FiscalYear,
  Goal,
  GoalStatus,
  GoalUpdate,
  LoginUser,
  UpdateGoalInput
} from './models';

/** Relative so the dev server proxy (proxy.conf.json) or a same-origin reverse proxy can forward it. */
const API_BASE = '/api';

@Injectable({ providedIn: 'root' })
export class RpiApiService {
  private readonly http = inject(HttpClient);

  /** Signs in with an email and password. Fails with 401 when they do not match. */
  login(email: string, password: string): Observable<LoginUser> {
    return this.http.post<LoginUser>(`${API_BASE}/auth/login`, { email, password });
  }

  getLoginUsers(): Observable<LoginUser[]> {
    return this.http.get<LoginUser[]>(`${API_BASE}/dev/users`);
  }

  getMyGoals(): Observable<Goal[]> {
    return this.http.get<Goal[]>(`${API_BASE}/goals`);
  }

  /** Goals of one of the current user's direct reports (the API rejects anyone else). */
  getGoalsFor(employeeUserId: number): Observable<Goal[]> {
    const params = new HttpParams().set('employeeUserId', employeeUserId);
    return this.http.get<Goal[]>(`${API_BASE}/goals`, { params });
  }

  /** Direct reports of the current user (empty when the user is not a manager). */
  getEmployee(employeeUserId: number): Observable<Employee> {
    return this.http.get<Employee>(`${API_BASE}/employees/${employeeUserId}`);
  }

  getMyEmployees(managerUserId?: number): Observable<Employee[]> {
    const params = managerUserId === undefined ? undefined : new HttpParams().set('managerUserId', managerUserId);
    return this.http.get<Employee[]>(`${API_BASE}/employees`, { params });
  }

  getGoal(goalId: number): Observable<Goal> {
    return this.http.get<Goal>(`${API_BASE}/goals/${goalId}`);
  }

  /** The update history of a goal, newest first. */
  getGoalUpdates(goalId: number): Observable<GoalUpdate[]> {
    return this.http.get<GoalUpdate[]>(`${API_BASE}/goals/${goalId}/updates`);
  }

  /** The statuses available in the status dropdown. */
  getGoalStatuses(): Observable<GoalStatus[]> {
    return this.http.get<GoalStatus[]>(`${API_BASE}/goal-statuses`);
  }

  /** Records a progress update (status, percent, notes) and returns the goal with its new status. */
  addGoalUpdate(goalId: number, input: AddGoalUpdateInput): Observable<Goal> {
    return this.http.post<Goal>(`${API_BASE}/goals/${goalId}/updates`, input);
  }

  /** Quick status change; the API carries forward the previous percent and notes. */
  setGoalStatus(goalId: number, goalStatusId: number): Observable<Goal> {
    return this.http.put<Goal>(`${API_BASE}/goals/${goalId}/status`, { goalStatusId });
  }

  getFiscalYears(): Observable<FiscalYear[]> {
    return this.http.get<FiscalYear[]>(`${API_BASE}/fiscal-years`);
  }

  createGoal(input: CreateGoalInput): Observable<Goal> {
    return this.http.post<Goal>(`${API_BASE}/goals`, input);
  }

  updateGoal(goalId: number, input: UpdateGoalInput): Observable<Goal> {
    return this.http.put<Goal>(`${API_BASE}/goals/${goalId}`, input);
  }

  deleteGoal(goalId: number): Observable<void> {
    return this.http.delete<void>(`${API_BASE}/goals/${goalId}`);
  }
}
