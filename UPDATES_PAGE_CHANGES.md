# Updates page - what changed

New page: /goals/:goalId/updates  (opened from the "Updated Nov 26 >" link on a goal card)

Backend (RpiApi)
- GET /api/goals/{id}/updates   update history, newest first (status, percent, notes, who, when)
- New: GoalUpdateResponse; GoalUpdateRepository.GetByGoalAsync; GoalService.GetUpdatesAsync
- Same permissions as the rest: you, or your manager

Web (RpiWeb)
- New: features/goal-updates/*   timeline page with an Add update button
- Goal card: notes moved off the card, "Updated ..." is now the link, weight chip reads "Weight 50%" in gray
- Changed: app.routes.ts, models.ts, rpi-api.service.ts, goal-view.ts, goals.component.*
