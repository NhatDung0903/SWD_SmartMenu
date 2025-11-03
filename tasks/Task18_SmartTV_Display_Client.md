# Task 18 - SmartTV Display Client

**Goal**
Build the SmartTV display application that renders published playlists in real time for customer-facing screens.

**Scope & Deliverables**
- Lightweight web/desktop client consuming SignalR updates and playlist JSON.
- Rendering engine supporting scheduled transitions, media playback, and offline cache.
- Health heartbeat back to server (Task 09) with error handling.
- Configuration UI for device pairing and network settings.

**References**
- UC-09, UC-10, UC-11 interactions with SmartTV devices.
- Device service specifications (Section IV packages).

**Dependencies**
- Tasks 01–17.

**Acceptance Criteria**
- Client renders playlists according to schedule with accurate timing.
- Handles offline mode with cached data and syncs once online.
- Sends heartbeat/metrics as defined, visible in admin dashboard.
- Automated/device tests simulate playlist playback scenarios.
