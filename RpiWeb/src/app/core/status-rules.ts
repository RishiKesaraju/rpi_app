import { Goal, GoalStatus } from './models';

export interface StatusThresholds { onTrackMaxBehind: number; atRiskMaxBehind: number; }
export const DEFAULT_STATUS_THRESHOLDS: StatusThresholds = { onTrackMaxBehind: 10, atRiskMaxBehind: 20 };
const ORG_KEY = 'rpi.statusThresholds.organization.v1';
const GOAL_KEY = 'rpi.statusThresholds.goals.v1';

export function getOrganizationThresholds(): StatusThresholds {
  try { return { ...DEFAULT_STATUS_THRESHOLDS, ...JSON.parse(localStorage.getItem(ORG_KEY) || '{}') }; }
  catch { return { ...DEFAULT_STATUS_THRESHOLDS }; }
}
export function saveOrganizationThresholds(value: StatusThresholds): void { localStorage.setItem(ORG_KEY, JSON.stringify(value)); }
export function resetOrganizationThresholds(): void { localStorage.removeItem(ORG_KEY); }
export function getGoalThresholds(goalId: number): StatusThresholds | null {
  try { const map = JSON.parse(localStorage.getItem(GOAL_KEY) || '{}'); return map[String(goalId)] ?? null; }
  catch { return null; }
}
export function saveGoalThresholds(goalId: number, value: StatusThresholds): void {
  const map = JSON.parse(localStorage.getItem(GOAL_KEY) || '{}'); map[String(goalId)] = value; localStorage.setItem(GOAL_KEY, JSON.stringify(map));
}
export function clearGoalThresholds(goalId: number): void {
  const map = JSON.parse(localStorage.getItem(GOAL_KEY) || '{}'); delete map[String(goalId)]; localStorage.setItem(GOAL_KEY, JSON.stringify(map));
}
export function thresholdsForGoal(goalId: number): StatusThresholds { return getGoalThresholds(goalId) ?? getOrganizationThresholds(); }

function weekdayCount(start: Date, end: Date): number {
  if (end < start) return 0;
  let count = 0; const cursor = new Date(start); cursor.setHours(12, 0, 0, 0);
  while (cursor <= end) { const day = cursor.getDay(); if (day !== 0 && day !== 6) count++; cursor.setDate(cursor.getDate() + 1); }
  return count;
}
export function expectedProgress(goal: Goal, now = new Date()): number | null {
  if (!goal.startDate || !goal.targetDate) return null;
  const start = new Date(`${goal.startDate}T12:00:00`); const end = new Date(`${goal.targetDate}T12:00:00`); const today = new Date(now); today.setHours(12,0,0,0);
  if (end < start) return null;
  const total = weekdayCount(start, end); if (total <= 0) return null;
  if (today < start) return 0; if (today >= end) return 100;
  const elapsed = weekdayCount(start, today); return Math.min(100, Math.max(0, Math.round((elapsed / total) * 100)));
}
export type AutoStatus = 'NOT_STARTED' | 'COMPLETED' | 'OVERDUE' | 'ON_TRACK' | 'AT_RISK' | 'BEHIND';
export function calculateAutoStatus(goal: Goal, actual: number | null, rules = thresholdsForGoal(goal.goalId), now = new Date()): { status: AutoStatus; expected: number | null; gap: number | null; tone: string; label: string } {
  const expected = expectedProgress(goal, now); const start = goal.startDate ? new Date(`${goal.startDate}T00:00:00`) : null; const deadline = goal.targetDate ? new Date(`${goal.targetDate}T23:59:59`) : null;
  if (actual !== null && actual >= 100) return { status:'COMPLETED', expected, gap:0, tone:'completed', label:'Completed' };
  if (start && now < start) return { status:'NOT_STARTED', expected, gap:null, tone:'none', label:'Not started' };
  if (deadline && now > deadline) return { status:'OVERDUE', expected, gap:expected === null || actual === null ? null : expected-actual, tone:'overdue', label:'Overdue' };
  if (expected === null || actual === null) return { status:'ON_TRACK', expected, gap:null, tone:'on-track', label:'On track (date/progress needed)' };
  const gap = expected - actual;
  if (gap <= rules.onTrackMaxBehind) return { status:'ON_TRACK', expected, gap, tone:'on-track', label:'On track' };
  if (gap <= rules.atRiskMaxBehind) return { status:'AT_RISK', expected, gap, tone:'soon', label:'At risk' };
  return { status:'BEHIND', expected, gap, tone:'overdue', label:'Behind schedule' };
}
export function statusIdForAuto(status: AutoStatus, statuses: GoalStatus[]): number | null {
  const aliases: Record<AutoStatus, string[]> = {
    ON_TRACK:['ON_TIME','ON_TRACK','GREEN'], AT_RISK:['DELAYED','AT_RISK','YELLOW','NEEDS_ATTENTION'], BEHIND:['BEHIND_SCHEDULE','BEHIND','RED'],
    COMPLETED:['COMPLETED','COMPLETE'], NOT_STARTED:['NOT_STARTED','NOT_STARTED_YET'], OVERDUE:['OVERDUE','BEHIND_SCHEDULE','BEHIND','RED']
  };
  const found = statuses.find(s => aliases[status].includes(s.code.toUpperCase().replace(/\s/g,'_')) || aliases[status].includes(s.name.toUpperCase().replace(/\s/g,'_')));
  return found?.goalStatusId ?? statuses[0]?.goalStatusId ?? null;
}
