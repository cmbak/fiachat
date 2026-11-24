## ADDED Requirements

### Requirement: Google OAuth sign-in
The system SHALL allow a user to sign in with their Google account via Firebase Authentication from the React app.

#### Scenario: User signs in successfully
- **WHEN** a signed-out user clicks the auth button and completes the Google sign-in popup
- **THEN** the app's auth state updates to the authenticated Firebase `User`, and the navbar/auth button reflect the signed-in state

#### Scenario: User cancels sign-in
- **WHEN** a signed-out user opens the Google sign-in popup and closes it without completing sign-in
- **THEN** the app's auth state remains signed-out (`null`) and no error is shown as a fatal failure

### Requirement: Sign-out
The system SHALL allow a signed-in user to sign out, clearing their Firebase session.

#### Scenario: User signs out
- **WHEN** a signed-in user clicks the sign-out control
- **THEN** the app's auth state updates to signed-out (`null`) and the UI reverts to the signed-out navbar/auth button state

### Requirement: Auth state exposed to the app
The system SHALL expose the current auth state to any component in the React app through a shared provider, with three distinct states: unknown (initial load), signed-out, and signed-in.

#### Scenario: Initial load before Firebase resolves auth state
- **WHEN** the app first mounts and Firebase has not yet reported whether a session exists
- **THEN** the shared auth state is in the "unknown" state (equivalent to the Angular `AuthService`'s initial `undefined`), and dependent UI (e.g. auth button) SHALL treat this distinctly from "signed-out"

#### Scenario: Auth state updates propagate to all consumers
- **WHEN** the underlying Firebase auth state changes (sign-in or sign-out)
- **THEN** every component consuming the shared auth state re-renders with the new state without requiring a page reload
