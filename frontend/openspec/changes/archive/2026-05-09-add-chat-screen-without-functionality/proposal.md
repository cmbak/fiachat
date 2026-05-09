# Proposal: Add authenticated stewarding AI chat screen scaffold

## Summary

Add a new chat screen for authenticated users that presents a UI scaffold for asking AI questions about historical F1 stewarding decisions based on FIA documents. The screen is UI-only for this change: messaging is not yet wired to a real AI backend.

## What

- Introduce a new `ChatComponent` and route at `/chat`
- Restrict access to authenticated users only
- Display a mock chat interface with a header, static message list, and message input area
- Show placeholder conversation bubbles representing user prompts and AI-style responses
- Keep the send control non-functional or disabled to indicate that real AI chat integration is not implemented yet

## Why

- Establishes the primary UI for asking questions about stewarding decisions
- Ensures the feature is clearly scoped to authenticated users
- Provides a visible scaffold for future AI backend integration without prematurely adding service logic

## Scope

### In scope

- New authenticated chat route and standalone component
- Placeholder UI and styling for a stewarding decision chat conversation view
- Disabled or no-op input controls
- Local dummy messages only

### Out of scope

- Real AI backend integration
- WebSocket, Firestore, Firebase, or API-driven messaging for chat itself
- Actual document search or stewarding decision reasoning logic

## Success criteria

- `/chat` route renders a chat screen for authenticated users
- UI shows at least two dummy messages and a chat input area
- The send button is visible but disabled or intentionally non-operational
- No messaging network calls are added in this change
