# Specs: Authenticated stewarding AI chat screen scaffold

## Route

- `GET /chat` loads the chat screen via Angular router
- The route is defined in `src/app/app.routes.ts`
- The screen is intended for authenticated users only

## UI requirements

- The `ChatComponent` renders a header with `FIA Stewarding Chat` or similar label
- A static list of chat bubbles is displayed
- Example messages should include at least two entries
- Each bubble should visually distinguish between user questions and AI-style responses
- The chat input footer is present with a text input and send button
- The send button is disabled or clicking it does nothing

## Behavior

- No messaging service is called when the page loads or when the send button is clicked
- The component only displays hard-coded sample messages
- No chat persistence or local storage should be added in this change

## Quality

- The new screen is responsive enough for standard desktop/mobile layout
- Styling is clean and consistent with the existing app design approach
- The route does not crash when visited directly
