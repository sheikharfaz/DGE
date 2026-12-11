# F01: Authentication and session
Status: Done (approved 2026-12-11) · Stories: US-1, US-2, US-3, US-4

## Goal
Only signed-in demo users can use the app, for 15 minutes per sign-in. Contract: [API spec](../../API-SPEC.md).

## Requirements
### F01-REQ-01 Login
- **F01-AC-01.1** Valid credentials return `token`, `expiresAt`, `username`.
- **F01-AC-01.2** Invalid credentials return 401 titled "Invalid username or password".
- **F01-AC-01.3** A missing username or password returns 400.
- **F01-AC-01.4** The token expires 15 minutes after sign-in.

### F01-REQ-02 Protected API
- **F01-AC-02.1** News and favourites endpoints return 401 without a token.
- **F01-AC-02.2** An expired token is rejected with no clock-skew grace.

### F01-REQ-03 Web session
- **F01-AC-03.1** Signed-out visits to `/` or `/favorites` redirect to `/login`.
- **F01-AC-03.2** Logout removes the token and returns to `/login`.
- **F01-AC-03.3** On expiry or any 401, the user lands on `/login` with "Your session has expired. Please sign in again."
- **F01-AC-03.4** Wrong credentials show the error and stay on `/login`.

## Out of scope
Sign-up, password reset, roles, refresh tokens.
