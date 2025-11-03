# Task 05 - Menu Items & Pricing

**Goal**
Implement comprehensive product, category, and pricing management including POS synchronization capabilities (UC-05 and UC-10).

**Scope & Deliverables**
- CRUD APIs/UI for categories and products with bulk import (CSV) and validation (unique SKU, price >= 0).
- Price versioning and effective-dated pricing structures compatible with playlists.
- Integration hooks for POS updates (receiving webhooks, manual sync triggers).
- Display of availability flags and pricing history in admin interface.
- Business rules for managing combos, modifiers, and allergens/nutrition (per feature FE-05).

**References**
- UC-05, UC-10 descriptions.
- Major Feature FE-02, FE-05.

**Dependencies**
- Tasks 01, 02, 03, 04.

**Acceptance Criteria**
- Products stored with audit trail; price changes propagate to cache/SignalR.
- Bulk import handles success/failure reporting and rollback on validation errors.
- POS sync endpoint updates pricing in under required latency with conflict handling.
- Automated tests cover CRUD, validation, and POS ingest scenarios.
