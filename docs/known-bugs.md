# Known bugs

## Art Institute of Chicago images are refused with 403

- Status: open
- Found: 2026-12-27
- Where: `paperframe-server/Services/ArtChicagoService.cs`, `iiifUrl`; the same URL is in `ArtChicagoServiceTests.TestRealDownload`

The app asks for images at size `!843,843`. The image server refuses that size with `403` and the header `x-iiif-verdict: reject-nonzoom-size`.
The size in the Art Institute's API docs, `843,`, returns `200` for the same image.

Effects:

- `ArtChicago` frames cannot load new images.
- `TestRealDownload` calls the live server, so it fails, the CI test job fails, and no Docker image is built.

Fix: request `/full/843,/0/default.jpg`. This limits the width only, so portrait images arrive taller than 843 px. Check that they still fit the screen.
`TestRealDownload` should not block releases when an outside server changes. Move it out of the CI run or replace it with a mocked test.

## Calendar put January events before today at year end

- Status: fixed 2026-12-27
- Where: `paperframe-server/Services/CalendarLayoutService.cs`, the `GroupBy` in `CompileScript`

Events were sorted by the difference in day of the year, which ignored the year. They are now sorted by the number of days between the two local dates.
