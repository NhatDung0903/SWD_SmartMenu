# Task 07 - Playlist Management

**Goal**
Enable creation and maintenance of playlists comprising template instances as described in UC-07.

**Scope & Deliverables**
- Playlist CRUD APIs with status workflow (Draft, Ready, Published, Archived).
- Playlist item ordering, duration settings, and validation.
- UI for drag-and-drop ordering, bulk duration edits, status transitions.
- Business rules ensuring only approved instances can be added and publish prerequisites are met.

**References**
- UC-07 description.
- Playlist package description (Section IV.3.1).

**Dependencies**
- Tasks 01–06.

**Acceptance Criteria**
- Playlists persist with ordered items and durations.
- Validation prevents duplicates, missing durations, or invalid states.
- Publish action signals downstream systems (SignalR notification stub).
- Tests cover playlist lifecycle and business rules.
