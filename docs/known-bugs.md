# Known bugs

## Art Institute of Chicago images were refused with 403

- Status: fixed 2026-12-27
- Where: `paperframe-server/Services/ArtChicagoService.cs`, `iiifUrl`; the same URL is in `ArtChicagoServiceTests.TestRealDownload`

The app asked for images at size `!843,843`. The image server refuses that size with `403` and the header `x-iiif-verdict: reject-nonzoom-size`.
The app now asks for `843,`, the size in the Art Institute's API docs.

`TestRealDownload` still calls the live server. If that server changes again, the test fails, the CI test job fails, and no Docker image is built.

## Calendar put January events before today at year end

- Status: fixed 2026-12-27
- Where: `paperframe-server/Services/CalendarLayoutService.cs`, the `GroupBy` in `CompileScript`

Events were sorted by the difference in day of the year, which ignored the year. They are now sorted by the number of days between the two local dates.
