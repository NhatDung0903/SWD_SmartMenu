# Task 04 - Template Management

**Goal**
Provide full CRUD and asset management for menu templates per UC-04, enabling reusable layouts with metadata and media storage.

**Scope & Deliverables**
- Backend APIs & services for creating, editing, duplicating, archiving, and deleting `MenuTemplate` entities.
- Handle layout JSON, metadata, and media uploads to file storage/cloud (per architecture plan).
- Version history for templates with change tracking and rollback.
- UI screens for template listing, preview, designer (drag-and-drop or form-based), and detail view.
- Validation rules for layout schema and required placeholders aligning with TemplateInstance requirements.

**References**
- UC-04 description (Section II.5.2.2).
- Template package description (Section IV.3.1).

**Dependencies**
- Tasks 01, 02, 03.

**Acceptance Criteria**
- Templates persist with associated media references, accessible via repository queries.
- UI supports uploading assets and editing layout JSON safely (validation errors surfaced).
- Archived templates excluded from selection lists but retained for audit.
- Unit/integration tests ensure template lifecycle and API contract stability.
