## Why

The frontend is currently an Angular 20 SPA. We want to move to React so the frontend stack matches team expertise and the broader ecosystem (libraries, hiring, tooling) going forward. The app is still small (auth button, navbar, modal, chat shell with `sendMessage()` not yet implemented), so this is the cheapest point to make the switch before more UI logic accumulates on top of Angular.

## What Changes

- **BREAKING**: Replace the Angular 20 SPA (`frontend/`) with a new React SPA. The existing `frontend/` Angular app, its `angular.json`, Angular CLI tooling, and `*.component.ts`/`.html`/`.css` structure are removed.
- Re-implement existing UI pieces as React components: top navbar, auth button, chat panel (message list + input), and the modal dialog.
- Re-implement `AuthService` (Firebase Google OAuth) as a React context/hook (`useAuth`), preserving the same sign-in/sign-out behavior and the `User | null | undefined` state semantics.
- Replace Angular CLI build/test tooling with a React-appropriate toolchain (Vite) and replace the Karma/Jasmine-less vitest setup with vitest + React Testing Library.
- Re-create Tailwind CSS v4 styling in the new build (Tailwind is build-tool agnostic, but the PostCSS/Vite wiring changes).
- Carry over the `/query` API integration (currently unimplemented `sendMessage()`) as the first fully working feature in React, since there's no working Angular behavior to preserve there.
- Update root-level scripts/docs (`CLAUDE.md`, any CI config) that reference Angular-specific commands (`ng serve`, `npm start` semantics, Angular test runner).

## Capabilities

### New Capabilities
- `frontend-chat-ui`: React-based chat interface — message list, input box, sending a question to `POST /query` and rendering the answer/history.
- `frontend-auth`: React-based Firebase Google OAuth sign-in/sign-out flow and auth state exposed to the rest of the app.
- `frontend-shell`: Top-level app shell — navbar, routing, and modal dialog infrastructure in React.

### Modified Capabilities
- None. No existing `openspec/specs/` capability currently documents frontend behavior (all existing specs are backend/ingestion-focused), so this change introduces new capabilities rather than modifying existing ones.

## Impact

- **Code**: Entire `frontend/` directory (Angular app, components, services, config, build tooling) is replaced by a new React app, most likely still rooted at `frontend/`.
- **Build/test tooling**: `package.json` scripts change (`ng serve` → Vite dev server, Angular's test runner → vitest + RTL); `angular.json`, `tsconfig.app.json`/`tsconfig.spec.json` Angular-specific config removed; new Vite config added.
- **Dependencies**: Remove `@angular/*` packages; add `react`, `react-dom`, a router (e.g. `react-router`), Vite + `@vitejs/plugin-react`, `firebase` SDK (kept), Tailwind v4 wired for Vite, `@testing-library/react`.
- **No backend impact**: `FormulaChatApi/` and `python/ingester/` are unaffected; the `/query` contract consumed by the frontend is unchanged.
- **Docs**: `CLAUDE.md` frontend command block (`npm start`, `npm test`, `npm run build`) needs updating to reflect the new toolchain once implemented.
