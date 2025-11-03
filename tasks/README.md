# SmartMenu Project Task Breakdown

| Task | Title | Summary |
| --- | --- | --- |
| 01 | Platform & Architecture Setup | Initialize solution aligned with layered MVC architecture (Section V.1) |
| 02 | Database Schema & Infrastructure | Design SQL Server schema & EF Core migrations per class diagram (Section IV.4, IV.5) |
| 03 | Authentication & Role Management | Implement user/role flows UC-01, UC-02, UC-03 |
| 04 | Template Management | Build template CRUD, asset handling per UC-04 |
| 05 | Menu Items & Pricing | Implement product/category management, POS sync rules per UC-05 & UC-10 |
| 06 | Template Instance Composer | Bind templates with menus per UC-06 |
| 07 | Playlist Management | CRUD playlist & items per UC-07 |
| 08 | Scheduling Engine | Schedule playlists w/ conflict resolution per UC-08 |
| 09 | Device & Deployment Sync | Device registry, SignalR sync for SmartTVs |
| 10 | POS Integration Service | REST adapter for price ingest per NF & UC-10 |
| 11 | Inventory Integration Service | Stock sync pipeline per UC-11 |
| 12 | Payment Integration | Payment intents via ZaloPay per UC-13 |
| 13 | Reporting & Analytics | Dashboards/logs per UC-12 |
| 14 | Audit & Logging | System-wide audit trail per UC-14 |
| 15 | Background Jobs & Monitoring | Backup, integrity checks, monitoring per NFR table |
| 16 | Caching Layer | Response caching & invalidation per NF requirements |
| 17 | Admin Web UI | Razor UI for all admin flows |
| 18 | SmartTV Display Client | Real-time playlist rendering for SmartTV |
| 19 | API Documentation & Testing | End-to-end + automated tests/documentation |
| 20 | Deployment & Service Discovery | SOA/service discovery setup per Section VI |

See individual task files in this directory for detailed scope & acceptance criteria.
