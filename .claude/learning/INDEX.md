# Concept Index

Software engineering concepts noted during this project. Primary source: *Designing Data-Intensive Applications* (DDIA) by Martin Kleppmann.

<!-- Entries are appended automatically by the learn-concept skill -->

- [Atomicity](concepts/atomicity.md) — All-or-nothing database operations; why you can't safely write related records in separate transactions
- [Job Scheduling Patterns](concepts/job-scheduling-patterns.md) — Cron jobs vs. long-running daemons vs. event-driven; when to use each
- [Integration Testing](concepts/integration-testing.md) — Testing your code against real external dependencies (DBs, APIs) to catch gaps that mocks hide
- [Replica Set](concepts/replica-set.md) — Group of MongoDB nodes that replicate data from one primary; required for multi-document transactions
- [Transient Errors and Retry with Exponential Backoff](concepts/transient-errors-retry-backoff.md) — Temporary failures that self-resolve on retry; handled safely with backoff + jitter to avoid thundering herd
