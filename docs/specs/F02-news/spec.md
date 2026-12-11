# F02: Merged news
Status: Done (approved 2026-12-11) · Stories: US-5, US-6, US-7, US-8, US-9, US-11, US-12, US-13

## Goal
One de-duplicated, newest-first list from Spaceflight News and Hacker News that survives a source failing. Mapping and dedupe rules: [Data spec](../../DATA-SPEC.md).

## Requirements
### F02-REQ-01 Merge
- **F02-AC-01.1** Items from both sources use our model, newest first.
- **F02-AC-01.2** Missing fields are handled: HN without URL links to its discussion, HTML is stripped, empty strings become null.
- **F02-AC-01.3** Same URL (ignoring scheme, `www`, trailing slash, fragment, tracking params) appears once.
- **F02-AC-01.4** Same normalised title (16+ characters) appears once.
- **F02-AC-01.5** The richer duplicate wins and keeps the earliest date.

### F02-REQ-02 Resilience
- **F02-AC-02.1** One source failing still returns the other, listed in `failedSources`.
- **F02-AC-02.2** A slow source is cut off after the timeout.
- **F02-AC-02.3** All sources failing returns 503.

### F02-REQ-03 Search and paging
- **F02-AC-03.1** Pages slice the merged list (strategy: TAD §6).
- **F02-AC-03.2** Invalid `page`, `pageSize`, `search` length or `source` returns 400.
- **F02-AC-03.3** `hasMore` is false when the next page would exceed the fetch cap.

### F02-REQ-04 Cache (extra)
- **F02-AC-04.1** A repeated query within 3 minutes does not call the source again.
- **F02-AC-04.2** Failures are not cached.

### F02-REQ-05 Source filter (extra)
- **F02-AC-05.1** `source=spaceflight|hackernews` limits results to that source, in API and UI.

### F02-REQ-06 News page
- **F02-AC-06.1** Cards show image or placeholder, title, source, date, 3-line summary; clicking opens a new tab.
- **F02-AC-06.2** Search restarts at page 1; Previous is disabled on page 1, Next when there is no more.
- **F02-AC-06.3** Loading, error (with Retry), "No results" and source-down notice states exist.
