## Why

The Python ingestion worker (`ingester.py`) is partially implemented — it downloads and chunks PDFs but cannot generate embeddings or store them, has a broken entrypoint, no error isolation between jobs, and no retry mechanism. It cannot run end-to-end in its current state.

## What Changes

- Fix the broken entrypoint: add `asyncio` import, define `main()`, guard with `if __name__ == "__main__"`
- Move `init_beanie` to startup (called once), not inside the poll loop
- Read MongoDB connection string and database name from environment variables instead of hardcoded values
- Wrap each job in its own try/except so one failing PDF does not stop the rest of the batch
- Generate embeddings via Gemini Embedding 2 at 768 dimensions with `RETRIEVAL_DOCUMENT` task type
- Store embedded chunks in the MongoDB vector collection with schema `{text, embedding, publishTime}`
- Update `Job.status` to `COMPLETED` and `PdfInfo.status` to `indexed` after successful ingestion
- Implement exponential backoff retry: on failure increment `attempts`, set `retry_after = now + 2^attempts` seconds, reset status to `PENDING`; after 3 attempts set status to `FAILED`
- Add `retry_after` datetime field to the `Job` model; poll query filters on `retry_after <= now`
- Configure `MarkdownTextSplitter` with explicit `chunk_size=1000` and `chunk_overlap=200`

## Capabilities

### New Capabilities
- `ingestion-pipeline`: End-to-end worker that takes a pending Job, downloads and chunks the linked PDF, generates embeddings, stores vectors in MongoDB, and handles job lifecycle (success, retry, failure)

### Modified Capabilities

## Impact

- **Code**: `python/ingester/ingester.py`, `python/ingester/models/job.py`
- **APIs**: No API changes — this is a worker process
- **Dependencies**: `google-genai` (or `google-generativeai`) Python SDK for Gemini embeddings
- **Systems**: Requires `MONGODB_CONNECTION_STRING`, `MONGODB_DATABASE_NAME`, and `GEMINI_API_KEY` environment variables
