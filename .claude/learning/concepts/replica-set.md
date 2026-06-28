# Replica Set (MongoDB)

**DDIA Reference:** Chapter 5 — Replication, p.151–194
*(Supplementary: MongoDB docs — Replica Sets)*

---

## In a sentence

A replica set is a group of MongoDB nodes that all hold the same data, where one node accepts writes and automatically copies them to the others — providing fault tolerance and the ability to run multi-document transactions.

---

## Overview

A replica set consists of one **primary** node and one or more **secondary** nodes. All writes go to the primary; the primary records each write to an **oplog** (operations log), and secondaries tail that oplog to replicate the changes asynchronously. If the primary fails, the remaining nodes hold an election and promote a new primary automatically.

Replication in MongoDB is **single-leader** (called "primary-based" in MongoDB's terminology). This matches what DDIA calls leader-based replication: only one node accepts writes at a time, which avoids write conflicts but means that writes are unavailable during the brief window of a failover election.

Transactions are the key reason this matters for your scraper. MongoDB's multi-document ACID transactions use a two-phase commit protocol internally, and that protocol requires all participants to agree on a consistent view of the oplog. A standalone (single) node has no oplog replication machinery, so the transaction coordinator has nothing to coordinate with — hence the `IllegalOperation` error you saw. Even a replica set of one node (a single-node replica set) satisfies this requirement because the oplog infrastructure exists.

Secondaries can be configured to serve reads, which distributes read load but introduces **replication lag** — a secondary may be slightly behind the primary, so reads from a secondary might return stale data. For most workloads you read from the primary to get strongly consistent results.

---

## Example

**Context:** The FIA Chat scraper writes a `PdfInfo` document and a `Job` document atomically in a single transaction so the ingester never sees a `Job` without its linked `PdfInfo`.

**How it applies:**
1. The pipeline calls `client.start_session()` and `session.start_transaction()`.
2. MongoDB's transaction coordinator records a transaction ID on the primary's oplog.
3. Both `insert_one` calls are buffered under that transaction.
4. On `commit`, the primary writes both documents and advances the oplog; secondaries replicate both atomically.
5. If the primary crashes mid-transaction before commit, the transaction is automatically rolled back — neither document lands in the database.

In your integration test, using `MongoDbContainer` with `--replSet rs0` and calling `replSetInitiate` gives the container the oplog infrastructure MongoDB needs, even though there's only one node.

---

## Pros

- Automatic failover — if the primary dies, a secondary is elected without manual intervention
- Enables multi-document ACID transactions (required for oplog-based coordination)
- Secondaries can serve reads, offloading the primary
- Rolling upgrades are possible by upgrading secondaries one at a time

## Cons / Trade-offs

- More complex to set up than a standalone node (minimum 3 nodes recommended for a proper quorum in production)
- Replication is asynchronous by default — a crash immediately after a write acknowledges can lose that write if it hasn't replicated yet (mitigated by `writeConcern: majority`)
- Failover election takes a few seconds, during which writes are unavailable
- A single-node replica set (like in tests) gives you transactions but no actual redundancy

---

## Related concepts

- **Atomicity** — the property that transactions guarantee; replica sets are the prerequisite for multi-document atomicity in MongoDB
- **Replication Lag** — the delay between a write landing on the primary and appearing on a secondary; affects read-your-writes consistency
- **Leader Election** — the mechanism replica sets use to choose a new primary after a failure; requires a majority quorum to avoid split-brain

---

*Sources: DDIA Chapter 5 (Replication); MongoDB documentation — Replica Sets*
