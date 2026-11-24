## Context

The current frontend is an Angular 20 standalone-component SPA (`frontend/`) with Firebase Google OAuth (`AuthService`, a `BehaviorSubject<User | null | undefined>`), a `ChatComponent` whose `sendMessage()` is not yet implemented, a `ModalComponent`, a `NavbarComponent`, and an `AuthButtonComponent`. It talks to `FormulaChatApi`'s single `POST /query` endpoint. Styling is Tailwind CSS v4. The app is small and has no working chat flow yet, which makes now the cheapest point to swap frameworks — there's little Angular-specific behavior to faithfully port, mostly structure and auth plumbing.

## Goals / Non-Goals

**Goals:**
- Replace the Angular SPA with an equivalent React SPA with no loss of functionality (navbar, auth button, modal, chat shell).
- Implement the first working `sendMessage()` → `POST /query` flow in React as part of this change, since there is no Angular behavior to preserve there.
- Keep Firebase Google OAuth and the existing auth state shape (effectively `user: User | null | undefined`).
- Keep Tailwind CSS v4 for styling.
- Keep the backend (`FormulaChatApi/`, `python/ingester/`) and its `/query` contract completely untouched.

**Non-Goals:**
- No redesign of the UI/UX — this is a framework migration, not a visual refresh.
- No change to the backend API shape, MongoDB schema, or ingestion pipeline.
- No introduction of server-side rendering (SSR) or a meta-framework (Next.js) — a plain client-side Vite + React SPA is sufficient, matching the current Angular SPA's deployment model.
- No state-management library (Redux/Zustand) — app state is small enough for React context + component state.

## Decisions

- **Build tool: Vite + `@vitejs/plugin-react`, not Create React App or Angular's esbuild-based builder.** CRA is unmaintained; Vite is the de facto standard for React SPAs, has fast HMR, and has first-class Tailwind v4 integration via `@tailwindcss/vite`. Alternative considered: keep using Angular CLI's builder shimmed for React — rejected, there's no supported way to do this.
- **Routing: `react-router` (v7, data-mode disabled — simple `<BrowserRouter>` with route elements).** The app only has a couple of routes/views today; React Router is the standard choice and mirrors Angular's `app.routes.ts` structure closely enough to port directly. Alternative: no router, single view with conditional rendering — rejected because `app.routes.ts` already exists, implying more than one route is expected.
- **Auth: a `AuthProvider` React context + `useAuth()` hook wrapping the Firebase JS SDK, replacing the RxJS `BehaviorSubject` in `AuthService`.** React context is the idiomatic equivalent of Angular's injectable singleton service for shared auth state; the Firebase SDK itself is framework-agnostic so the underlying calls (`signInWithPopup`, `onAuthStateChanged`, etc.) carry over almost unchanged. Alternative: a third-party Firebase-React library (e.g. `react-firebase-hooks`) — rejected to avoid an extra dependency for what is a thin wrapper.
- **Component structure: one directory per feature under `src/` (`navbar/`, `auth-button/`, `modal/`, `chat/`), mirroring the existing Angular layout.** Minimizes mental remapping during the port and keeps the PR reviewable file-by-file. Each becomes `ComponentName.tsx` + co-located `ComponentName.test.tsx` (CSS consolidated into Tailwind classes directly in JSX, dropping the per-component `.css` files where they only held Tailwind `@apply` rules).
- **Testing: vitest + `@testing-library/react` + `@testing-library/jest-dom`.** The project already uses vitest for the Angular frontend, so the test runner stays the same; only the renderer/assertions swap from Angular's `TestBed` to RTL. Alternative: Jest — rejected, no reason to diverge from the already-adopted vitest runner.
- **Styling: Tailwind CSS v4 via `@tailwindcss/vite`, same `styles.css` entry point content ported as-is.** Tailwind v4's utility classes are framework-agnostic; only the build plugin changes from Angular's PostCSS integration to Vite's.
- **Chat data flow: a small typed `api/queryClient.ts` module wrapping `fetch` to `POST /query`, called from the chat component via a `useState`/`useEffect`-based hook (no data-fetching library).** The app makes exactly one kind of request; adding React Query or similar is unjustified complexity for this scope.
- **Migration strategy: replace `frontend/` in place within this one change (not a parallel `frontend-react/` directory merged later).** The app is small enough that an incremental side-by-side migration would cost more in dual-maintenance than it saves; a single cutover PR is more reviewable here. Alternative: strangler-fig side-by-side migration — rejected as overkill for an app this size.

## Risks / Trade-offs

- [Firebase Auth behavior subtly diverges between the RxJS `BehaviorSubject` pattern and a React context (e.g. timing of the initial `undefined` → `null`/`User` transition, which the UI may depend on to show a loading state)] → Port `AuthService`'s state machine (`undefined` = unknown/loading, `null` = signed out, `User` = signed in) explicitly into the hook and cover it with a unit test asserting the same three states.
- [Losing test coverage during the cutover, since Angular's `*.spec.ts` files (`app.component.spec.ts`, `auth-button.component.spec.ts`, `navbar.component.spec.ts`, `modal.component.spec.ts`) cannot run against React components] → Write RTL equivalents for each existing spec before deleting the Angular ones, as part of the same tasks that port each component.
- [Tailwind v4 + Vite wiring differs enough from Tailwind v4 + Angular that visual regressions slip through unnoticed] → Manually compare the running app (navbar, modal, auth button, chat shell) against the current Angular app in a browser before merging.
- [This is a full rewrite with no incremental rollback once `frontend/` is replaced] → Land the whole migration on a branch, keep the Angular app's final commit easily revertable via git history, and only merge once the React app is verified working end-to-end (including a real `/query` round trip) in the browser.

## Migration Plan

1. Scaffold a new Vite + React + TypeScript app (fresh `package.json`, `vite.config.ts`, Tailwind v4 wiring) replacing the Angular tooling in `frontend/`.
2. Port `AuthService` → `AuthProvider`/`useAuth`, preserving the `undefined`/`null`/`User` state semantics.
3. Port `NavbarComponent`, `AuthButtonComponent`, `ModalComponent` as React components, wiring `AuthButtonComponent` to `useAuth`.
4. Port `ChatComponent` and implement `sendMessage()` against `POST /query` for the first time.
5. Port routing (`app.routes.ts` → `react-router` routes) and the root `App` component (`app.component.*`).
6. Port each existing `*.spec.ts` to an RTL `*.test.tsx`, then delete the Angular sources and tooling.
7. Manually verify in the browser: sign-in/sign-out, navbar rendering, modal open/close, and a real question round-tripped through `/query`.
8. Update `CLAUDE.md`'s frontend command block to the new `npm` scripts.

No automated rollback is needed beyond standard git revert, since this ships as a single branch/PR and the backend is unaffected.

## Open Questions

- Should `react-router` be added now even though there may currently be only one real route, or should routing be deferred until a second route is actually needed? (Default assumption: keep it, since `app.routes.ts` already exists in the Angular app.)
- Does the team want to keep per-component CSS files for anything beyond Tailwind utility classes (e.g. complex animations), or should everything collapse into Tailwind classes in JSX?
