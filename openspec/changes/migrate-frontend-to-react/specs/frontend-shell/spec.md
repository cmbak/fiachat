## ADDED Requirements

### Requirement: Top navigation bar
The system SHALL render a top navbar on every page of the React app, showing the app identity and the auth button.

#### Scenario: Navbar renders on load
- **WHEN** the app loads any route
- **THEN** the navbar is visible at the top of the page and contains the auth button

### Requirement: Modal dialog infrastructure
The system SHALL provide a reusable modal dialog component that can be opened and closed, rendering above the rest of the app content.

#### Scenario: Modal opens and closes
- **WHEN** a component triggers the modal to open
- **THEN** the modal is rendered visibly over the page content, and closing it (via its close control) removes it from view without navigating away from the current route

### Requirement: Client-side routing
The system SHALL route between the app's views on the client side without a full page reload, mirroring the existing Angular route structure.

#### Scenario: Navigating between routes
- **WHEN** the user navigates to a different in-app route (e.g. via a link or programmatic navigation)
- **THEN** the corresponding view renders without a full browser page reload, and the navbar persists across the navigation
