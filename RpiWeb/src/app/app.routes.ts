import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';
import { managerGuard } from './core/manager.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  {
    path: 'login',
    title: 'Sign in · RPI Valent',
    loadComponent: () => import('./features/login/login.component').then((m) => m.LoginComponent)
  },
  {
    path: 'settings/status-rules',
    title: 'Goal Status Rules · RPI Valent',
    canActivate: [authGuard],
    loadComponent: () => import('./features/settings/status-settings.component').then((m) => m.StatusSettingsComponent)
  },
  {
    path: 'goals',
    title: 'Goals · RPI Valent',
    canActivate: [authGuard],
    loadComponent: () => import('./features/goals/goals.component').then((m) => m.GoalsComponent)
  },
  {
    path: 'goals/:goalId/updates',
    title: 'Goal updates · RPI Valent',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/goal-updates/goal-updates.component').then((m) => m.GoalUpdatesComponent)
  },
  {
    path: 'team',
    title: 'Team · RPI Valent',
    canActivate: [authGuard, managerGuard],
    loadComponent: () => import('./features/team/team.component').then((m) => m.TeamComponent)
  },
  {
    path: 'team/:employeeId/reports',
    title: 'Team reports · RPI Valent',
    canActivate: [authGuard, managerGuard],
    loadComponent: () => import('./features/team/team.component').then((m) => m.TeamComponent)
  },
  {
    path: 'team/:employeeId',
    title: 'Team goals · RPI Valent',
    canActivate: [authGuard, managerGuard],
    // Same screen as /goals; it detects the employeeId route parameter.
    loadComponent: () => import('./features/goals/goals.component').then((m) => m.GoalsComponent)
  },
  { path: '**', redirectTo: 'login' }
];
