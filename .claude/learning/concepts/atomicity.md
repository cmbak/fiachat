# Atomicity

**DDIA Reference:** Chapter 7 — Transactions, p. 223–260

---

## In a sentence

Atomicity guarantees that a group of database operations either all succeed together or all fail together — there's no in-between state where some succeed and others don't.

---

## Overview

Atomicity is the "A" in ACID. It solves a fundamental problem: operations often need to read and write *multiple* pieces of data to accomplish a logical task, and if the system fails partway through, you end up in an inconsistent state.

**The Problem Without Atomicity:**
Imagine you're transferring money from account A to B. You need to:
1. Debit account A
2. Credit account B

If the system crashes after step 1 but before step 2, money vanishes. Neither the database nor the user knows whether the transfer succeeded or failed.

**How Atomicity Works:**
A database transaction wraps a sequence of operations and guarantees: either all of them commit to the database (become permanent), or none of them do. The system itself handles partial failures — if anything goes wrong after step 1, it automatically rolls back step 1, as if it never happened.

**Key Variants:**
- **Single-object writes** (e.g., update one JSON document): Many databases provide atomicity for free.
- **Multi-object transactions** (e.g., update two tables): Traditional databases like PostgreSQL handle these with locks and rollback. NoSQL databases often don't, making this harder.
- **Distributed transactions** (e.g., write to two different databases): Very difficult; requires complex protocols like two-phase commit, which are slow and unreliable.

**Common Misconception:**
Atomicity is often confused with consistency. Atomicity is about *technical correctness* — preventing half-finished writes. Consistency is about *business correctness* — preventing invalid states (e.g., money is never created or destroyed, it only moves).

---

## Example

**Context:** Your FIA scraper finds a new document and needs to create two related records:
- `PdfInfo` — metadata about the document (URL, title, publish date)
- `Job` — a work ticket telling the ingester to process it

You decide to write them in two separate database calls, not a transaction.

**What can go wrong:**

*Scenario 1: Orphaned Job*
```
Time  Operation              State
──────────────────────────────────────────────────
T1    Write Job              ✓ Job exists, PENDING
T2    [CRASH]
T3    Write PdfInfo          ✗ Never happens
      Restart...
      Ingester polls, finds Job, tries to fetch PdfInfo
      ✗ PdfInfo not found → Job fails permanently
```

*Scenario 2: Orphaned PdfInfo*
```
Time  Operation              State
──────────────────────────────────────────────────
T1    Write PdfInfo          ✓ PdfInfo exists
T2    [CRASH]
T3    Write Job              ✗ Never happens
      Restart...
      PdfInfo sits in database forever, never processed
      Scraper has no way to know it's incomplete
```

**With atomicity (single transaction):**
```
Time  Operation              State
──────────────────────────────────────────────────
T1    Start transaction
T2    Write PdfInfo
T3    Write Job
T4    [CRASH]
      (Within transaction, before commit)
T5    Restart...
      DB automatically rolls back both writes
      Neither record exists
      Scraper can safely retry
```

---

## Pros

- **Consistency guarantee** — You never see half-finished operations in your database; either a logical operation succeeded or it didn't.
- **Easier recovery** — After a failure, you don't have to reason about partial state; you just retry the whole operation.
- **Correctness by default** — You write the code to do the right thing, and the database enforces it, even if the system fails.

## Cons / Trade-offs

- **Locking overhead** — Multi-object transactions require the database to lock rows/documents to prevent other clients from interfering, which can reduce throughput.
- **Complexity** — Implementing transactions (especially distributed ones) is harder and slower than not having them.
- **Not universally available** — Many NoSQL databases (MongoDB in early versions, DynamoDB, Cassandra) didn't support multi-object transactions, forcing you to build application-level consistency.
- **Deadlocks** — If two transactions lock resources in different orders, they can deadlock, requiring retry logic.

---

## Related concepts

- **ACID Properties** — Atomicity is one of four guarantees; Consistency and Isolation are closely related.
- **Transaction Isolation** — How do concurrent transactions see each other's changes? Atomicity alone isn't enough; you also need isolation levels (read uncommitted, read committed, etc.).
- **Idempotency** — If you can't rely on atomicity (e.g., in distributed systems), make your operations safe to retry by ensuring they're idempotent.
- **Two-Phase Commit** — The protocol databases use to implement distributed transactions; notoriously slow and fragile.
- **Write-Ahead Logging** — The technique databases use under the hood to make transactions durable.

---

*Sources: DDIA Chapter 7; PostgreSQL documentation on transactions*
