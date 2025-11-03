# Task 08 - Scheduling Engine

**Goal**
Provide scheduling capabilities that assign playlists to devices/stores with conflict management per UC-08.

**Scope & Deliverables**
- CRUD for schedules including recurrence rules, priority, start/end times.
- Conflict detection/resolution algorithms (priority-based) with UI feedback.
- Calendar visualization and bulk assignment to device groups.
- Integration with device service to push schedule updates in real time.

**References**
- UC-08 description.
- Schedule package description (Section IV.3.1).

**Dependencies**
- Tasks 01–07.

**Acceptance Criteria**
- Scheduling API rejects overlapping playlists unless priority resolves conflict.
- Device assignments stored and propagated to devices/SignalR groups.
- UI displays upcoming schedules and conflict warnings.
- Tests validate recurrence parsing and conflict handling.
