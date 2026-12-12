# Header and UI polish - what changed (web app only, no backend changes)

New shared pieces
- src/app/shared/icon.component.ts            small outline icon set (settings, logout, chevron, user, users, plus)
- src/app/shared/header-actions.component.ts  Settings + Sign out + avatar, identical on every page

Pages now using the shared header
- Goals, Team (and View Team), Updates, Settings

Logic changes
- Settings button now works on the Team page (it was disabled)
- Settings "Back" returns to the page you came from (was always /goals)
- Sign out / settings handlers removed from Goals and Team (live in the shared component)
- Team page: a person whose goals cannot be read shows "Goals unavailable" (no more stuck "Loading..."), View Goals is hidden for them, and the totals show a dash

Visual fixes
- --primary-soft was #1f008457, which CSS reads as a translucent indigo; now a soft green
- Dark mode: brighter good / warning / danger colors so status tags are readable
- Mobile: header icons right-aligned, title on its own line; team card stripe spans the full card
- Settings: spacing above "Special rules (fixed)"
