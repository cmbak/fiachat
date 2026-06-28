## Tasks

### 1. Add `retry_after` field to `Job` model

- [x] In `python/ingester/models/job.py`, add `from datetime import datetime`
- [x] Add field `retry_after: datetime = datetime.min` — defaults to `datetime.min` so existing jobs without the field are immediately eligible

---

### 2. Add dependencies and environment config

- [x] Add `google-genai` to `python/ingester/requirements.txt` (or `pyproject.toml`)
- [x] Add a `.env.example` file in `python/ingester/` listing: `MONGODB_CONNECTION_STRING`, `MONGODB_DATABASE_NAME`, `MONGODB_VECTOR_COLLECTION_NAME`, `GEMINI_API_KEY`
- [x] At the top of `ingester.py`, read and validate these four vars with `os.environ` — raise `ValueError` with a clear message if any is missing

---

### 3. Fix the broken entrypoint

- [x] Add `import asyncio` and `import os` to `ingester.py`
- [x] Define `async def main()` that initialises Beanie once, then calls `poll_pending_jobs()` in a loop (or once — a simple single-pass is fine to start)
- [x] Move `asyncio.run(main())` inside `if __name__ == "__main__":` guard (currently it is at module level with no guard, which crashes on import)

---

### 4. Move `init_beanie` out of the poll loop

- [x] In `main()`, call `init_beanie(database=db, document_models=[Job, PdfInfo])` once using `AsyncMongoClient(connection_string)[database_name]`
- [x] Remove `init_beanie` and the hardcoded `AsyncMongoClient("string here")` from `poll_pending_jobs()`
- [x] Accept the `AsyncMongoClient` (or the database object) as a parameter to `poll_pending_jobs()`, or close over it — the key invariant is it is created once

---

### 5. Fix the `client.name` / hardcoded connection string bug

This is fixed as part of task 4 — using the env var DB name string directly removes both the hardcoded connection string and the `client.name` misuse.

---

### 6. Add poll query filter for `retry_after`

- [x] Change `Job.find(Job.status == JobStatus.PENDING)` to also filter `Job.retry_after <= datetime.utcnow()` so jobs in their backoff window are skipped
- [x] Import `datetime` in `ingester.py`

---

### 7. Wrap each job in its own try/except

- [x] Inside `poll_pending_jobs()`, wrap the body of the `async for job in ...` loop in `try/except Exception`
- [x] On exception: call the retry/failure handler (task 9) so no exception propagates and remaining jobs in the batch are still processed

---

### 8. Configure `MarkdownTextSplitter` with explicit chunk params

- [x] Change `MarkdownTextSplitter()` to `MarkdownTextSplitter(chunk_size=1000, chunk_overlap=200)`

---

### 9. Implement retry with exponential backoff

- [x] Add a helper method `async def _handle_failure(self, job: Job)` to `Ingester`:
  - Increment `job.attempts`
  - If `job.attempts >= 3`: set `job.status = JobStatus.FAILED`
  - Else: set `job.retry_after = datetime.utcnow() + timedelta(seconds=2 ** job.attempts)`, set `job.status = JobStatus.PENDING`
  - Call `await job.save()`
- [x] Call `_handle_failure(job)` from the `except` block added in task 7

---

### 10. Update job and document status after successful ingest

- [x] After `await self.ingest(pdf_info)` succeeds: set `job.status = JobStatus.COMPLETED` and `await job.save()`
- [x] In `ingest()` after all chunks are stored: set `pdf_info.status = PdfInfoStatus.INDEXED` and `await pdf_info.save()`

---

### 11. Generate embeddings

- [x] Add `_generate_embeddings(self, chunks: list[str]) -> list[list[float]]` to `Ingester`:
  - Instantiate `google.genai.Client(api_key=self._gemini_api_key)`
  - Call `client.models.embed_content(model="gemini-embedding-2", contents=chunks, config=types.EmbedContentConfig(task_type="RETRIEVAL_DOCUMENT", output_dimensionality=768))`
  - Return the list of embedding vectors (one per chunk)
- [x] Pass `GEMINI_API_KEY` into the `Ingester` constructor and store as `self._gemini_api_key`

---

### 12. Store embedded chunks in MongoDB

- [x] Add `_store_chunks(self, chunks: list[str], embeddings: list[list[float]], publish_time: datetime, db)` to `Ingester`:
  - Parse `publish_time` from the ISO 8601 string `PdfInfo.publish_date`
  - Build a list of dicts: `{"text": chunk, "embedding": embedding, "publishTime": publish_time}`
  - Insert into the configured vector collection using the motor/pymongo `db[vector_collection_name].insert_many(docs)`
- [x] Pass `MONGODB_VECTOR_COLLECTION_NAME` and the database object into `Ingester` (or into `ingest()`)

---

### 13. Wire embeddings and storage into `ingest()`

- [x] In `ingest()`, after `pdf_chunks = await self._get_pdf_chunks_from_url(...)`:
  - Call `embeddings = self._generate_embeddings(pdf_chunks)`
  - Call `await self._store_chunks(pdf_chunks, embeddings, pdf_info.publish_date, db)`
- [x] Remove the two TODO comments

---

### 14. Unit tests (pytest)

Create `python/ingester/tests/test_ingester.py`.

Use `pytest` with `pytest-asyncio` for async tests. Mock external I/O with `unittest.mock.AsyncMock` / `MagicMock` — no real MongoDB or Gemini calls.

- [x] **Retry backoff — first failure**: given a job with `attempts=0`, when `_handle_failure` is called, assert `job.attempts == 1`, `job.status == PENDING`, and `job.retry_after` is approximately `utcnow() + 2s`
- [x] **Retry backoff — second failure**: given `attempts=1`, assert `job.attempts == 2` and `job.retry_after ≈ utcnow() + 4s`
- [x] **Max attempts → FAILED**: given `attempts=2`, when `_handle_failure` is called, assert `job.status == FAILED` and `job.attempts == 3`
- [x] **Job isolation**: mock `ingest()` to raise on the first job and succeed on the second; call `poll_pending_jobs()`; assert the second job's `ingest()` is still called
- [x] **Successful job marks completed**: mock `ingest()` to succeed; assert `job.status == COMPLETED` and `pdf_info.status == INDEXED` after `poll_pending_jobs()` runs
- [x] **Poll query skips jobs in backoff window**: create two mock jobs — one with `retry_after` in the future (should be skipped) and one eligible; assert `ingest()` is called exactly once for the eligible job

---

## Verification

- [ ] Run `python ingester.py` with all env vars set and a pending job in MongoDB — the job should move to `completed` and chunks appear in the vector collection
- [ ] Remove `GEMINI_API_KEY` from the environment and confirm the worker exits with a clear error before connecting
- [ ] Run `pytest python/ingester/tests/` — all tests pass
