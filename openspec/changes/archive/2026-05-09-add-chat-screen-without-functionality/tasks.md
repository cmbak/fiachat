# Tasks: Add chat screen without functionality

- [x] Create `ChatComponent`
  - Add `chat.component.ts`, `chat.component.html`, and `chat.component.css`
  - Implement a standalone Angular component for the chat screen
  - Add static stewarding-focused sample messages in the component class

- [x] Add router entry
  - Update `src/app/app.routes.ts`
  - Add route `{ path: 'chat', component: ChatComponent }`
  - Mark the route as intended for authenticated users

- [x] Build the chat UI
  - Add a header, message list, and footer input area
  - Display two or more sample chat bubbles with user question and AI response examples
  - Show a disabled or no-op send button

- [x] Verify behavior
  - Navigate to `/chat` in the browser as an authenticated user
  - Confirm the screen renders without errors
  - Confirm the send button does not trigger messaging logic

- [x] Optional cleanup
  - Ensure the new component does not add unnecessary dependencies
  - Keep the change limited to UI scaffolding only
