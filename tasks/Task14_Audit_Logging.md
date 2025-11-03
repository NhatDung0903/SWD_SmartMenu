# Task 14 - Audit & Logging

**Goal**
Implement centralized logging, auditing, and error tracking per UC-14 and non-functional requirements.

**Scope & Deliverables**
- Logging service capturing structured events (user actions, publish operations, device errors).
- Integration with Serilog/ELK or similar stack for persistence and visualization.
- API/UI for querying audit logs with filters (actor, date, severity, entity).
- Alerting on critical failures (email/SMS/webhook) and retention policy configuration.

**References**
- UC-14 description.
- Logging package description (Section IV.3.1).
- Non-functional requirement #6 Error Logging, #3 Performance Monitoring.

**Dependencies**
- Tasks 01–13.

**Acceptance Criteria**
- All modules emit structured logs consumed by logging service.
- Audit trail available in UI/exportable for compliance.
- Alerts triggered on defined thresholds.
- Tests verify log persistence and API filtering correctness.
