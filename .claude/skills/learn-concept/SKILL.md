---
name: learn-concept
description: Capture important software engineering concepts encountered in conversation. Creates a structured note with a DDIA reference, plain explanation, detailed overview, worked example, pros/cons, and related concepts. Stored in .claude/learning/concepts/.
metadata:
  author: fiachat
  version: "1.0"
---

You are capturing a software engineering concept into a persistent knowledge base.

## When to fire

Fire this skill **automatically** (without waiting for the user to ask) whenever you encounter a concept in conversation that:
- Is foundational to distributed systems, databases, or data-intensive applications (e.g. replication, sharding, consistency models, indexing, caching, message queues, transactions, CAP theorem)
- Is core software engineering knowledge any mid-to-senior engineer should own (e.g. SOLID principles, event sourcing, CQRS, circuit breakers, backpressure, idempotency)
- Comes up naturally while explaining code, reviewing a design, or discussing architecture

You may also be invoked manually: `/learn-concept <concept name>`

Do NOT fire for:
- Language-specific syntax or library APIs
- Project-specific implementation details
- Concepts already noted (check index first)

---

## Steps

### 1. Check the index

Read `.claude/learning/INDEX.md`. If the concept already has an entry, skip to step 4 (update only if you have meaningfully new information to add).

### 2. Research the concept

Use your training knowledge. Primary source is **Designing Data-Intensive Applications (DDIA) by Martin Kleppmann**. Cite chapter and page range where applicable. Use supplementary sources (Martin Fowler, AWS/Google docs, academic papers) when DDIA doesn't cover it.

### 3. Write the concept file

Create `.claude/learning/concepts/<kebab-case-name>.md` using the template below. Be thorough but clear — write for a developer who knows how to code but hasn't studied this concept formally.

### 4. Update the index

Append a one-line entry to `.claude/learning/INDEX.md`:
```
- [Concept Name](concepts/<kebab-case-name>.md) — one-line hook
```

### 5. Notify the user

After writing, briefly surface the concept in your response. One or two sentences max — don't interrupt the flow of the main conversation. Example:
> "Noted replication lag in `.claude/learning/concepts/replication-lag.md`"

---

## Concept file template

```markdown
# <Concept Name>

**DDIA Reference:** Chapter X — <Chapter Title>, p.<page range>
*(or: Not covered in DDIA. Supplementary: <source>)*

---

## In a sentence

<One sentence. No jargon. What it is and why it matters.>

---

## Overview

<3–6 paragraphs covering the concept in depth. Include:
- The problem it solves
- How it works mechanically
- Key variants or subtypes if applicable
- Any important nuance or common misconception>

---

## Example

**Context:** <Where this concept naturally arises — describe a realistic scenario>

**How it applies:**
<Walk through concretely how the concept plays out in that scenario. Include specifics — numbers, sequences of events, failure modes.>

---

## Pros

- <Benefit 1>
- <Benefit 2>
- <Benefit 3>

## Cons / Trade-offs

- <Trade-off 1>
- <Trade-off 2>
- <Trade-off 3>

---

## Related concepts

- **<Related concept>** — <one-line relationship, e.g. "the consistency model you usually need alongside this">
- **<Related concept>** — <one-line relationship>
- **<Related concept>** — <one-line relationship>

---

*Sources: DDIA Chapter X; <any supplementary source>*
```
