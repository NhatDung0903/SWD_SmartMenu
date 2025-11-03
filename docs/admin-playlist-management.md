# Admin Portal Playlist Management

## Pages

| Page | Path | Description |
| --- | --- | --- |
| Playlists Index | `/Playlists/Index` | Lists playlists with quick publish action and links to edit/items. |
| Create Playlist | `/Playlists/Create` | Adds new playlist records. |
| Edit Playlist | `/Playlists/Edit/{id}` | Updates playlist metadata. |
| Playlist Items | `/Playlists/Items/{id}` | Manages playlist ordering, durations, and previews template instances. |

## Workflow

1. Create a new playlist and add approved template instances via the Items page.
2. Preview the playlist instance data to confirm SKUs resolve correctly.
3. Publish the playlist from the index page once ready.

Login with one of the seeded accounts (Administrator `admin@smartmenu.local` / `Admin@123`, Brand Manager `brand.manager@smartmenu.local` / `Manager@123`, Store Staff `store.staff@smartmenu.local` / `Staff@123`) before accessing these pages.

## Manual Testing Checklist

- Create playlist, add at least two instances, ensure ordering/durations persist.
- Attempt to publish empty playlist (should fail via API with validation).
- Preview items and confirm resolved products list matches expected SKUs.
- Change playlist status back to Draft and confirm updates are allowed.

SignalR endpoint `/hubs/playlists` is registered for future real-time notifications; current admin UI polls via API.
