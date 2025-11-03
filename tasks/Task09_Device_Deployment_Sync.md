# Task 09 - Device & Deployment Sync

**Goal**
Manage store devices and ensure real-time content delivery to SmartTV displays, fulfilling FE-05, UC-09, and device package requirements.

**Scope & Deliverables**
- Device registration and management APIs (status, last seen, assigned store/manager).
- SignalR hub (or equivalent) for pushing playlist/schedule updates and receiving health pings.
- SmartTV provisioning workflow (pairing codes, enrollment, heartbeat monitoring).
- Admin dashboards for device status and manual refresh commands.

**References**
- UC-09 description (Preview & Publish / device interactions).
- Device package description (Section IV.3.1).
- Non-functional requirement: Real-Time Data Sync.

**Dependencies**
- Tasks 01–08.

**Acceptance Criteria**
- Devices can register/authenticate and receive assigned playlists in real time.
- Health monitoring updates status/last_seen_at automatically.
- Admin UI allows controlling devices (refresh, disable, assign schedules).
- Integration tests simulate device connections verifying push workflows.
