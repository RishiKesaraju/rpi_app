# Status button + Add update popup - what changed

Run order: 1) Database/rpi_status_names.sql  2) restart the API  3) npm start

Backend (RpiApi)
- GET  /api/goal-statuses               list of statuses for the dropdown
- POST /api/goals/{id}/updates          save a full update (status, percent, progress, issues, next steps)
- PUT  /api/goals/{id}/status           quick status change (carries forward the last percent and notes)
- GET  /api/goals (and create/update)   each goal now includes currentStatus (latest update) or null
- New: GoalStatusRepository, GoalUpdateRepository, GoalStatusService, GoalStatusesController
- Changed: GoalService, GoalsController, IGoalService, GoalResponse, both DependencyInjection files
- Permissions reuse EmployeeAccessPolicy: you can update your own goals and your direct reports' goals.

Web (RpiWeb)
- Goal card: Status button (inline choices), Add update button, status chip, percent bar, latest notes
- New popup: goal-update-form.component (status dropdown, progress %, progress notes, issues, next steps)
- Card color now comes from the saved status; goals with no update keep the due-date color
- Team page uses the same color logic

Database
- Database/rpi_status_names.sql renames the sample statuses to On time / Delayed / Behind schedule
