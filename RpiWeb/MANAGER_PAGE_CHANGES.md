# Manager page - what changed

New files
- src/app/core/manager.guard.ts            Only managers may open /team pages
- src/app/features/team/team.component.*   Manager landing page: list of direct reports with goal summary

Changed files
- src/app/app.routes.ts                    Adds /team and /team/:employeeId
- src/app/core/models.ts                   Adds Employee; optional employeeUserId when creating a goal
- src/app/core/rpi-api.service.ts          Adds getMyEmployees() and getGoalsFor(employeeUserId)
- src/app/features/login/login.component.ts  Managers land on /team, employees on /goals
- src/app/features/goals/goals.component.*   Same screen now also shows a direct report's goals (/team/:id)
- src/app/features/goals/goal-form.component.ts  Manager can add a goal for the employee being viewed

No backend changes. Uses GET /api/employees and GET /api/goals?employeeUserId=.
