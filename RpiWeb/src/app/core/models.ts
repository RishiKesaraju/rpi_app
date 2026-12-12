/** Mirrors the API contracts. DateOnly values travel as `yyyy-MM-dd` strings. */

export interface LoginUser {
  userId: number;
  fullName: string;
  jobTitle: string | null;
  isManager: boolean;
}

export interface FiscalYear {
  fiscalYearId: number;
  name: string;
  startDate: string;
  endDate: string;
}

/** A status a goal update can use (the dropdown options). */
export interface GoalStatus {
  goalStatusId: number;
  code: string;
  name: string;
  description: string | null;
  sortOrder: number;
}

/** The latest progress update recorded on a goal. */
export interface GoalCurrentStatus {
  goalStatusId: number;
  code: string;
  name: string;
  percentComplete: number | null;
  progress: string | null;
  issues: string | null;
  nextSteps: string | null;
  updatedAt: string;
}

/** One entry in a goal's update history (GET /api/goals/{id}/updates). */
export interface GoalUpdate {
  goalUpdateId: number;
  goalId: number;
  goalStatusId: number;
  statusCode: string;
  statusName: string;
  percentComplete: number | null;
  progress: string | null;
  issues: string | null;
  nextSteps: string | null;
  updatedByUserId: number;
  updatedByName: string;
  createdAt: string;
}

/** Body of POST /api/goals/{id}/updates. */
export interface AddGoalUpdateInput {
  goalStatusId: number;
  percentComplete: number | null;
  progress: string | null;
  issues: string | null;
  nextSteps: string | null;
}

export interface Goal {
  goalId: number;
  fiscalYearId: number;
  employeeUserId: number;
  createdByUserId: number;
  title: string;
  description: string | null;
  expectedResult: string | null;
  startDate: string | null;
  targetDate: string | null;
  weight: number | null;
  displayOrder: number;
  createdAt: string;
  /** Latest progress update, or null when none has been recorded yet. */
  currentStatus: GoalCurrentStatus | null;
}

/** A direct report returned by GET /api/employees. */
export interface Employee {
  userId: number;
  employeeNumber: string | null;
  fullName: string;
  email: string;
  jobTitle: string | null;
  department: string | null;
  isManager: boolean;
}

export interface CreateGoalInput {
  fiscalYearId: number;
  /** Set by a manager creating a goal for a direct report; omit to create one for yourself. */
  employeeUserId?: number;
  title: string;
  description: string | null;
  expectedResult: string | null;
  startDate: string | null;
  targetDate: string | null;
  weight: number | null;
  displayOrder: number;
}

export type UpdateGoalInput = Omit<CreateGoalInput, 'fiscalYearId' | 'employeeUserId'>;
