# Design: Authenticated stewarding AI chat screen scaffold

## User flow

- An authenticated user navigates to `/chat`
- The app loads `ChatComponent`
- The screen displays a chat header, a scrollable conversation area, and an input area
- The user sees placeholder messages and can type into the input field, but sending is disabled or a no-op

## Component structure

- `ChatComponent`
  - Standalone Angular component
  - Template includes:
    - page title/header
    - static message list with stewarding question/answer examples
    - input field and send button
  - Simple component state holds dummy messages for display only

## Routing and access

- Add route entry in `src/app/app.routes.ts`
- Route path: `chat`
- Component: `ChatComponent`
- The route should be intended for authenticated users only (guarding may be added later, but the proposal clearly scopes this feature to signed-in users)

## UI

- Header with title like `FIA Stewarding Chat`
- Conversation area with example bubbles such as:
  - one user prompt about a historical stewarding decision
  - one AI-style response referencing FIA documents
- Input footer with:
  - a text input (placeholder text: "Ask about a stewarding decision...")
  - a send button labeled `Send`
- Use CSS to separate chat body and footer with clear layout and spacing

## Constraints

- Keep this strictly UI-only
- Do not implement real AI chat backend or document search in this change
- Avoid adding new service dependencies for messaging
