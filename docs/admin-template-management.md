# Admin Portal Template Management

## Pages

| Page | Path | Description |
| --- | --- | --- |
| Templates Index | `/Templates/Index` | Lists all templates with actions to edit, view instances, or archive. |
| Create Template | `/Templates/Create` | Form for creating new templates with JSON layout and metadata payloads. |
| Edit Template | `/Templates/Edit/{id}` | Edit existing template details. |
| Template Instances | `/Templates/Instances/{id}` | Lists template instances, allows creating new ones, and previewing resolved data. |

## API Dependencies

Admin pages call SmartMenu API endpoints that must be available and authenticated:

- `GET /api/templates` – list templates
- `GET /api/templates/{id}` – get template detail
- `POST /api/templates` – create template
- `PUT /api/templates/{id}` – update template
- `POST /api/templates/{id}/archive` – archive template
- `GET /api/templates/{id}/instances` – list instances
- `POST /api/templates/{id}/instances` – create instance

## Configuration

`appsettings.json` in SmartMenu.AdminPortal contains `Api:BaseUrl` and `Jwt` settings required for the HttpClient. Adjust base URL to match API host.

Seeded credentials:
- Administrator – `admin@smartmenu.local` / `Admin@123`
- Brand Manager – `brand.manager@smartmenu.local` / `Manager@123`
- Store Staff – `store.staff@smartmenu.local` / `Staff@123`

## Testing

Manual walkthrough:
1. Navigate to Templates page; verify list loads.
2. Create new template; ensure it appears in list.
3. Edit template; confirm changes persist.
4. Create template instance, preview it (ensuring resolved products display), and verify it appears under Instances list.
5. Archive template; it should show archived status.

Automated UI tests to be added via Playwright in future iterations.
