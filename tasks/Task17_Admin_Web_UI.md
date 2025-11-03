# Task 17 - Admin Web UI

**Goal**
Deliver the SmartMenu web administration interface covering all management workflows for Administrators, Brand Managers, and Store Staff.

**Scope & Deliverables**
- Razor (or Blazor) pages for dashboard, user management, menu/template flows, playlists, schedules, devices, integrations, reports, and settings.
- Responsive design with role-based navigation and localization readiness.
- UI integration with SignalR for real-time updates and notifications.
- Accessibility compliance (WCAG AA) and input validation.

**References**
- All relevant use cases UC-01 through UC-14.
- High-level design Section IV.2 (Frontend Layer).

**Dependencies**
- Tasks 01–16.

**Acceptance Criteria**
- All use case flows operable end-to-end via the web UI.
- Role-based access masks/hides unauthorized features.
- Real-time notifications appear for schedule publishes, device alerts, sync statuses.
- UI tests (Playwright/Selenium) cover critical paths.
