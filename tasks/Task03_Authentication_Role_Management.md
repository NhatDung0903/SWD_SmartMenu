# Task 03 - Authentication & Role Management

**Goal**
Deliver secure authentication and authorization flows that satisfy UC-01, UC-02, and UC-03, supporting multiple user roles and OAuth options.

**Scope & Deliverables**
- Implement registration, login, logout, password reset, and token refresh endpoints.
- Integrate ASP.NET Identity (or custom auth) with JWT issuance and role-based access policies.
- Configure external OAuth providers (Google, Facebook) per non-functional requirements.
- Build admin UI for managing users (create/update/deactivate, assign roles/permissions JSON).
- Enforce security controls: password hashing, lockout, MFA-ready design, audit logging hooks.

**References**
- UC-01, UC-02, UC-03 descriptions in report Section II.5.2.2.
- Non-functional requirement "User Authentication" row.

**Dependencies**
- Tasks 01, 02.

**Acceptance Criteria**
- API endpoints covered by unit/integration tests verifying credential flows and role enforcement.
- Admin UI allows complete user lifecycle management with validation and feedback.
- Authentication middleware protects all module routes according to role matrix.
- Audit logs capture auth events (success, failure) for Task 14 consumption.
