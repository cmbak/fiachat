## Context

`ingester.py` currently downloads PDFs and splits them into chunks but cannot embed or store them, has no working entrypoint, no per-job error isolation, and no retry logic. The `.NET` API reads from the vector collection using the schema `{text, embedding, publishTime}` — the Python worker must write documents that match this shape exactly.

The `Job` model has an `attempts` field that implies retry was always intended but never implemented. The `retry_after` field needs to be added to make backoff queryable.

## Goals / Non-Goals

**Goals:**
- Worker runs end-to-end: pending job → embedded chunks in MongoDB
- One bad PDF does not stall the queue
- Failed jobs retry with exponential backoff and are eventually marked `failed`
- Config comes from environment variables, not hardcoded strings

**Non-Goals:**
- Scraper (writes Jobs/PdfInfo) — out of scope
- Distributed workers / concurrency — single-process polling only
- Observability / structured logging — separate concern

## Decisions

### Job model: add `retry_after` datetime field
The poll query must be able to filter on when a job is next eligible. Without a `retry_after` field the query has no way to enforce the backoff window — the job would be picked up immediately on the next poll cycle, making the backoff fiction.

`retry_after` defaults to `datetime.min` (or epoch) so new jobs are always eligible on first poll without special-casing.

Alternatives considered: sleeping inside the worker between retries — rejected because it blocks the process from picking up other jobs.

### Embedding: `google-genai` Python SDK
Use the official `google-genai` SDK (`from google import genai`) to call `gemini-embedding-2` with `output_dimensionality=768` and `task_type=RETRIEVAL_DOCUMENT`. This matches what the .NET API uses for query-time embeddings (which uses `RETRIEVAL_QUERY` — the asymmetry is intentional and how the model is trained).

Alternatives considered: calling the REST API directly — more control but more boilerplate; the SDK handles auth and retries.

### Chunk parameters: `chunk_size=1000`, `chunk_overlap=200`
FIA steward documents are dense legal text. Default LangChain chunk size (200 chars) would split mid-sentence and destroy context. 1000 characters preserves a meaningful decision excerpt; 200 overlap ensures a sentence straddling a chunk boundary appears in at least one chunk retrieved.

These values are a starting point — they can be tuned once retrieval quality is observable.

### `init_beanie` called once at startup
Moving Beanie initialisation out of `poll_pending_jobs()` and into `main()` means the MongoDB connection is established once. Calling it on every poll cycle reconnects unnecessarily.

### Max attempts: 3
After 3 failures a job is marked `failed` and requires manual intervention. The backoff windows are 2s, 4s, 8s — short because failures here are likely transient network errors (Gemini API, MongoDB). If the PDF itself is corrupt it will fail all 3 attempts and land in `failed` cleanly.

## Risks / Trade-offs

- **Chunk size is a guess** → Retrieval quality won't be known until the system is end-to-end and queries are tested. The chunk parameters are easy to change, but re-indexing existing documents requires re-running the worker.
- **No concurrency** → A single worker processes jobs sequentially. If the PDF is large or the Gemini API is slow, throughput is low. Acceptable for now; a task queue (Celery etc.) is the upgrade path.
- **`retry_after` field migration** → Existing `Job` documents in MongoDB don't have `retry_after`. Beanie will return `None` for the field. The poll query must handle `None` as eligible (treat as `datetime.min`).

## Open Questions

- Should `publishTime` be stored as UTC datetime or as a string? `PdfInfo.publish_date` is currently typed as `str` — needs a parsing decision (ISO 8601 assumed).
