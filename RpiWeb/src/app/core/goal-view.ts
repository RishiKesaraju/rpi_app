import { Goal, LoginUser } from './models';

export type DueTone = 'none' | 'on-track' | 'soon' | 'overdue';

const SOON_THRESHOLD_DAYS = 14;
const MS_PER_DAY = 24 * 60 * 60 * 1000;

/** Parses a `yyyy-MM-dd` value as a local date (avoids the UTC shift of `new Date(string)`). */
export function parseDate(value: string): Date {
  const [year, month, day] = value.split('-').map(Number);
  return new Date(year, month - 1, day);
}

/** Formats a date as `yyyy-MM-dd` in local time. */
export function toIsoDate(date: Date): string {
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${date.getFullYear()}-${month}-${day}`;
}

function daysUntil(value: string): number {
  const today = new Date();
  const todayStart = new Date(today.getFullYear(), today.getMonth(), today.getDate());
  return Math.round((parseDate(value).getTime() - todayStart.getTime()) / MS_PER_DAY);
}

const monthDay = new Intl.DateTimeFormat('en-US', { month: 'short', day: 'numeric' });
const monthDayYear = new Intl.DateTimeFormat('en-US', { month: 'short', day: 'numeric', year: 'numeric' });

export function dueTone(goal: Goal): DueTone {
  if (!goal.targetDate) {
    return 'none';
  }

  const days = daysUntil(goal.targetDate);
  return days < 0 ? 'overdue' : days <= SOON_THRESHOLD_DAYS ? 'soon' : 'on-track';
}

/** Maps a saved status to a card color. Works with the codes and the names the database may use. */
export function statusTone(status: { code: string; name: string }): DueTone {
  const text = `${status.code} ${status.name}`.toLowerCase().replace(/[_-]/g, ' ');
  // Shared mapping used by goal cards, quick-status choices, and update history.
  if (/\b(completed|complete|done|closed)\b/.test(text)) return 'on-track';
  if (/\b(not started|no progress)\b/.test(text)) return 'none';
  if (/\b(behind|red|late|overdue|off track|blocked)\b/.test(text)) return 'overdue';
  if (/\b(at risk|risk|delay|delayed|yellow|attention|warning|slipping)\b/.test(text)) return 'soon';
  return 'on-track';
}

/** The color of a goal card: its saved status when it has one, otherwise how close the due date is. */
export function goalTone(goal: Goal): DueTone {
  return goal.currentStatus ? statusTone(goal.currentStatus) : dueTone(goal);
}

export function percentLabel(value: number | null): string {
  return value === null ? '' : `${formatNumber(value)}%`;
}

/** "Nov 24" for a timestamp from the API (UTC, sent without a zone suffix). */
export function updatedLabel(value: string): string {
  const hasZone = /(Z|[+-]\d{2}:?\d{2})$/.test(value);
  const date = new Date(hasZone ? value : `${value}Z`);
  return Number.isNaN(date.getTime()) ? '' : monthDay.format(date);
}

const historyDate = new Intl.DateTimeFormat('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
const historyTime = new Intl.DateTimeFormat('en-US', { hour: 'numeric', minute: '2-digit' });

/** "Nov 26, 2026 · 11:02 AM" for a timestamp from the API (UTC, sent without a zone suffix). */
export function updateWhen(value: string): string {
  const hasZone = /(Z|[+-]\d{2}:?\d{2})$/.test(value);
  const date = new Date(hasZone ? value : `${value}Z`);
  return Number.isNaN(date.getTime()) ? '' : `${historyDate.format(date)} · ${historyTime.format(date)}`;
}

export function dueLabel(goal: Goal): string {
  if (!goal.targetDate) {
    return 'No due date';
  }

  const days = daysUntil(goal.targetDate);
  if (days < -1) return `Overdue by ${-days} days`;
  if (days === -1) return 'Overdue by 1 day';
  if (days === 0) return 'Due today';
  if (days === 1) return 'Due tomorrow';
  if (days <= SOON_THRESHOLD_DAYS) return `Due in ${days} days`;
  return `Due ${monthDay.format(parseDate(goal.targetDate))}`;
}

export function dateRangeLabel(goal: Goal): string {
  const start = goal.startDate ? parseDate(goal.startDate) : null;
  const target = goal.targetDate ? parseDate(goal.targetDate) : null;

  if (start && target) return `${monthDay.format(start)} → ${monthDayYear.format(target)}`;
  if (start) return `Starts ${monthDayYear.format(start)}`;
  if (target) return `Until ${monthDayYear.format(target)}`;
  return '';
}

export function weightLabel(weight: number | null): string {
  return weight === null ? '' : `${formatNumber(weight)}%`;
}

export function formatNumber(value: number): string {
  return String(Math.round(value * 100) / 100);
}

export function initials(user: Pick<LoginUser, 'fullName'>): string {
  return user.fullName
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0].toUpperCase())
    .join('');
}
