# F03: Favourites
Status: Done (approved 2026-12-11) · Stories: US-10

## Goal
Each user saves their own articles. Nobody can see or change anyone else's. Schema: [Data spec §4](../../DATA-SPEC.md).

## Requirements
### F03-REQ-01 Save
- **F03-AC-01.1** Saving a new article returns 201.
- **F03-AC-01.2** Saving it again returns 200 and creates no duplicate.
- **F03-AC-01.3** Missing `id`/`title`, or a non-http(s) URL, returns 400.

### F03-REQ-02 List and remove
- **F03-AC-02.1** The list contains my favourites, newest saved first.
- **F03-AC-02.2** Removing one returns 204.

### F03-REQ-03 Isolation and persistence
- **F03-AC-03.1** Bob never sees Alice's favourites.
- **F03-AC-03.2** Bob deleting Alice's favourite gets 404 and it survives.
- **F03-AC-03.3** Favourites survive an API restart.

### F03-REQ-04 UI
- **F03-AC-04.1** Every card has Save, which shows "Saved" and toggles off.
- **F03-AC-04.2** "My favourites" lists items with Remove and has an empty state.
