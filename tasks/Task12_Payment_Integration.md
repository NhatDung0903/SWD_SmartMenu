# Task 12 - Payment Integration

**Goal**
Provide optional payment workflows and gateway integration (e.g., ZaloPay) as defined in UC-13.

**Scope & Deliverables**
- Payment intent creation API for campaigns/add-ons, storing PaymentIntent entities.
- Gateway adapter (HTTP client) with secure credential management and webhook handling.
- UI for initiating payments, viewing status, and reconciling transactions.
- Audit logging and error handling for payment events.

**References**
- UC-13 description.
- Integration.payment package description (Section IV.3.1).

**Dependencies**
- Tasks 01–11.

**Acceptance Criteria**
- Successful payment flows update status lifecycle (Pending→Completed/Failed).
- Webhooks verified and idempotent; retries handled gracefully.
- UI presents transaction history and filters by status/date.
- Tests cover gateway stubs and failure scenarios.
