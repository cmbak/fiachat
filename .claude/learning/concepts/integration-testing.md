# Integration Testing

**DDIA Reference:** Not covered in DDIA.
*Supplementary: Martin Fowler — "IntegrationTest" (martinfowler.com); Gerard Meszaros — *xUnit Test Patterns**

---

## In a sentence

Integration tests verify that multiple components (your code + a real database, HTTP server, or external service) work correctly together — catching bugs that unit tests with mocks cannot.

---

## Overview

**The problem unit tests can't solve.** Unit tests isolate a single function or class, replacing all dependencies with fakes. This is fast and reliable but creates a gap: the fake MongoDB in your unit test might accept any data, while the real MongoDB enforces schema constraints, transaction semantics, or index behaviour that only surfaces at runtime. Your pipeline tests pass; production writes fail.

**What integration tests add.** Integration tests spin up real (or near-real) versions of external dependencies and exercise your code against them. The test inserts a document, reads it back, and asserts the actual stored value — no mocks in the data path. This validates that your code, the driver, and the database all behave together as expected.

**Scope and cost trade-off.** Integration tests are slower (seconds to start a container vs. milliseconds for a unit test) and require more infrastructure (Docker, network). The standard pyramid model keeps unit tests numerous and fast, with a smaller layer of integration tests covering the most critical boundaries: database writes, HTTP clients, message queues.

**Ephemeral infrastructure.** A key discipline is that each test run gets a fresh, isolated environment — typically a throwaway container. This prevents test pollution (one test's dirty data affecting another) and makes tests deterministic. Libraries like Testcontainers automate this: they start a real service in Docker before the test suite and tear it down after.

**What to test at this layer.** Good integration test targets: ORM/ODM queries, database transactions, migrations, pipeline writes, HTTP client calls to external APIs. Poor targets: pure business logic (unit tests are faster), UI rendering (e2e tests are better), or anything that requires mocking the DB anyway.

---

## Example

**Context:** A Scrapy pipeline (`MongoPipeline`) writes a `PdfInfo` document and a `Job` document to MongoDB in a single transaction. You want to verify the atomic write actually works — if an error occurs mid-way, neither document should exist.

**How it applies:**

1. Testcontainers starts a real MongoDB instance in Docker (takes ~2 seconds).
2. The test connects to it using the container's dynamically assigned port.
3. The test calls `pipeline._write_atomically(item)` against the real MongoDB.
4. The test asserts both `pdf_info` and `jobs` collections contain the expected documents.
5. A second test forces a failure after the `pdf_info` insert, then asserts the collection is empty (transaction rolled back).
6. After all tests, the container is stopped and removed.

A mock would have told you "insert_one was called twice." The integration test tells you "the transaction actually committed both documents, or rolled both back."

---

## Pros

- Catches driver/database behaviour gaps that mocks hide (e.g. transaction support, index constraints, encoding issues)
- High confidence in critical data paths (writes, reads, schema)
- Tests run against the exact same technology stack as production

## Cons / Trade-offs

- Slower than unit tests — container startup adds seconds per suite
- Requires Docker (or equivalent) available in CI and local environments
- Test data setup/teardown is more complex than mocking
- Flaky if infrastructure is slow or unavailable (network, Docker daemon)

---

## Related concepts

- **Unit testing** — the fast, isolated complement; run unit tests for logic, integration tests for I/O boundaries
- **Atomicity** — transactions are a prime candidate for integration testing, since mock DBs rarely enforce real rollback behaviour (see [[atomicity]])
- **Test isolation** — each test must start with a clean state; ephemeral containers (Testcontainers) enforce this automatically
- **End-to-end testing** — integration tests stop at the service boundary; e2e tests span the entire system (UI → API → DB)

---

*Sources: Martin Fowler, "IntegrationTest" (martinfowler.com); Gerard Meszaros, xUnit Test Patterns; Testcontainers documentation (testcontainers.com)*
