# Frontend

A React 19 + TypeScript SPA built with Vite, styled with Tailwind CSS v4. Firebase handles Google OAuth.

## Setup

Copy `.env.example` to `.env.local` and fill in the Firebase project config and API base URL:

```bash
cp .env.example .env.local
```

## Development server

```bash
npm install
npm run dev
```

Open `http://localhost:5173`. The app reloads automatically as you edit source files.

## Building

```bash
npm run build
```

Build output is written to `dist/`.

## Tests

```bash
npm test
```

Runs the vitest suite (React Testing Library) once. `npm run typecheck` runs TypeScript's type checker without emitting output.
