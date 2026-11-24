## 1. Scaffold the React app

- [x] 1.1 Create a new Vite + React + TypeScript project (`npm create vite@latest` equivalent) at `frontend/`, replacing the Angular project files (keep both on a branch until step 7 cutover is verified).
- [x] 1.2 Add `vite.config.ts` with `@vitejs/plugin-react` and `@tailwindcss/vite`.
- [x] 1.3 Port `styles.css` (Tailwind v4 entry point) into the new Vite app and confirm Tailwind classes compile.
- [x] 1.4 Add `react-router` and set up a root `<BrowserRouter>` in the app entry point.
- [x] 1.5 Add `vitest`, `@testing-library/react`, `@testing-library/jest-dom`, and `jsdom`; wire a `vitest.config.ts`/`setupTests.ts`.

## 2. Auth (`frontend-auth`)

- [x] 2.1 Create `AuthProvider` + `useAuth()` wrapping Firebase `onAuthStateChanged`, `signInWithPopup` (Google), and `signOut`, reproducing the `undefined` (unknown) → `null` (signed-out) → `User` (signed-in) state machine from the existing `AuthService`.
- [x] 2.2 Wrap the app root in `AuthProvider`.
- [x] 2.3 Write `AuthProvider`/`useAuth` tests covering: initial unknown state, sign-in success, sign-in cancellation, sign-out, and state propagation to consumers — porting assertions from `auth.service.spec.ts`.

## 3. Shell (`frontend-shell`)

- [x] 3.1 Port `NavbarComponent` → `Navbar.tsx`, rendering the auth button; port `navbar.component.spec.ts` → `Navbar.test.tsx`.
- [x] 3.2 Port `AuthButtonComponent` → `AuthButton.tsx`, wired to `useAuth()`; port `auth-button.component.spec.ts` → `AuthButton.test.tsx`.
- [x] 3.3 Port `ModalComponent` → `Modal.tsx` (open/close props or context-driven), rendered via a portal above page content; port `modal.component.spec.ts` → `Modal.test.tsx`.
- [x] 3.4 Port `app.routes.ts` → `react-router` route definitions matching the existing routes.
- [x] 3.5 Port the root `app.component.*` → `App.tsx`, assembling `Navbar`, the router's route outlet, and `Modal`; port `app.component.spec.ts` → `App.test.tsx`.

## 4. Chat UI (`frontend-chat-ui`)

- [x] 4.1 Create `api/queryClient.ts` with a typed `postQuery(question: string): Promise<QueryResponse>` wrapping `fetch` to `POST /query` against the `FormulaChatApi` base URL.
- [x] 4.2 Port `ChatComponent` → `Chat.tsx`: message list state, text input, submit handler.
- [x] 4.3 Implement `sendMessage()` in `Chat.tsx`: reject empty/whitespace input, append the user's message immediately, call `postQuery`, show a loading indicator for the in-flight exchange, and disable submission until it resolves.
- [x] 4.4 Append the returned answer to the message list on success; render an error state on failure (network error or non-success response) without crashing the chat view.
- [x] 4.5 Write `Chat.test.tsx` covering: empty-input rejection, successful send/receive round trip (mocked `queryClient`), loading state while in flight, and the error-state path.

## 5. Cutover and cleanup

- [ ] 5.1 Manually run the React app (`npm run dev`) against a running `FormulaChatApi`, and verify in the browser: sign-in, sign-out, navbar rendering, modal open/close, and a real question through the chat UI.
- [x] 5.2 Delete the remaining Angular-specific files (`angular.json`, `*.component.ts/.html/.css` not yet removed, Angular-only `tsconfig*.json` entries, `@angular/*` dependencies in `package.json`).
- [x] 5.3 Update `frontend/package.json` scripts (`start`, `test`, `build`) to the Vite/vitest equivalents.
- [x] 5.4 Update the `CLAUDE.md` "Frontend" command block to reflect the new `npm` scripts and tooling.
- [x] 5.5 Run `npm run build` and `npm test` in `frontend/` and confirm both succeed.
