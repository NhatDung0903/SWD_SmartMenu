# Task 02 - Database Schema & Infrastructure

**Goal**
Design and implement the SQL Server schema and Entity Framework Core infrastructure representing the class diagram and database specifications from Sections IV.4 and IV.5.

**Scope & Deliverables**
- Define entity classes and DbContext aggregating all domain models (User, Role, MenuTemplate, TemplateInstance, Product, Category, Playlist, PlaylistItem, Schedule, Store, Device, PaymentIntent, AuditLog, etc.).
- Configure entity relationships, constraints (unique SKU, non-negative price, composition relationships), and cascade rules per class diagram guidance.
- Create EF Core migrations initializing schema in SQL Server.
- Seed baseline data: default roles, admin user, sample stores/devices, templates, categories.
- Implement Unit of Work / Repository abstractions shared across modules.
- Document schema ERD and include SQL script export for reference.

**References**
- Section IV.4 Class Diagram specifications.
- Section IV.5 Database Design notes.

**Dependencies**
- Task 01.

**Acceptance Criteria**
- `dotnet ef database update` runs successfully using connection in `appsettings.json`.
- Database tables and relationships match report definitions (validated via ERD or schema snapshot).
- Repository interfaces expose CRUD + query methods for all aggregates.
- Automated migration script and seed routine covered by integration test or verification steps.
