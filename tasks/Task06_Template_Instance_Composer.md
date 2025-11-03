# Task 06 - Template Instance Composer

**Goal**
Allow Brand Managers to bind templates with product/price data to produce renderable `TemplateInstance` objects per UC-06.

**Scope & Deliverables**
- API for creating, editing, cloning, and versioning template instances linked to templates and menus.
- Data mapping UI that lets users select template placeholders and assign menu data dynamically.
- Validation ensuring required placeholders have data, with preview rendering support.
- Support for campaign metadata (dates, tags, channels) used by playlists and schedules.

**References**
- UC-06 description.
- TemplateInstance composition rules (Section IV.4).

**Dependencies**
- Tasks 01–05.

**Acceptance Criteria**
- Instances store serialized data JSON with references to products and template layout.
- Preview shows accurate binding using sample data.
- Versioning allows revert and audit tracking.
- Tests validate placeholder binding rules and data integrity.
