# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

FIA Chat is a RAG-powered chatbot for querying historical F1 steward decisions. The pipeline has three distinct stages handled by separate services:

1. **Python scraper (cron job)** — scrapes FIA for new documents, writes `PdfInfo` + `Job` records to MongoDB
2. **Python worker** — polls MongoDB for pending jobs, downloads and chunks PDFs, generates embeddings, stores vectors in MongoDB Atlas Vector Search
3. **.NET API + React frontend** — handles user queries: embeds the question, retrieves relevant chunks via vector search, generates an answer via Gemini

## Repository Structure

- `FormulaChatApi/` — ASP.NET Core 8.0 Web API (query path only)
- `frontend/` — React 19 SPA (Vite) with Firebase Auth and Tailwind CSS v4
- `python/ingester/` — Python worker that processes pending ingestion jobs

## Commands

### Python (shared venv)

A single virtual environment at the repo root is shared by both the scraper and the ingester.

```powershell
# Create and activate (Windows)
python -m venv venv
.\venv\Scripts\activate

# Install deps
pip install -r python/ingester/requirements.txt
pip install -r scraper/requirements.txt

# Run ingester (copy python/ingester/.env.example → .env first)
cd python/ingester
python ingester.py

# Run ingester tests
cd python/ingester
pytest

# Run scraper (copy scraper/.env.example → .env first)
cd scraper
python cli.py run
```

### Backend (FormulaChatApi)

```powershell
# Run the API
cd FormulaChatApi/FormulaChatApi
dotnet run

# Run all tests
cd FormulaChatApi
dotnet test

# Run a single test class
dotnet test --filter "FullyQualifiedName~VectorServiceTests"

# Run a single test method
dotnet test --filter "FullyQualifiedName~AddDocumentAsync_WithNoEmbeddings_ThrowsArgumentException"
```

### Frontend

```powershell
cd frontend
npm install
npm run dev       # vite — dev server on http://localhost:5173
npm test          # vitest
npm run typecheck # tsc --noEmit
npm run build     # production build
```

## Configuration

The backend reads config from `appsettings.json` and environment variables (env overrides appsettings).

Required settings:
- `Gemini:ApiKey` — Gemini API key
- `RagDbSettings:ConnectionString` — MongoDB Atlas connection string
- `RagDbSettings:DatabaseName`
- `RagDbSettings:VectorCollectionName` — collection storing embedded PDF chunks
- `RagDbSettings:QueryHistoryCollectionName` — collection storing Q&A history

For local development, use .NET User Secrets (the `UserSecretsId` is already set in the `.csproj`):
```powershell
dotnet user-secrets set "Gemini:ApiKey" "your-key"
dotnet user-secrets set "RagDbSettings:ConnectionString" "mongodb+srv://..."
```

## Architecture

### Data model (MongoDB)

Two collections feed the ingestion pipeline:

- **`PdfInfo`** — document metadata written by the scraper: `url`, `title`, `publish_date`, `status` (`pending_indexing` | `indexed`)
- **`Job`** — work items written by the scraper: `document_id` (ref to `PdfInfo`), `status` (`pending` | `processing` | `completed` | `failed`), `attempts`

The vector collection (name configured via `RagDbSettings:VectorCollectionName`) stores embedded chunks written by the worker and read by the .NET API.

### Python scraper (cron job — not yet implemented)

Intended flow: scrape the FIA website for new published documents, insert a `PdfInfo` record and a corresponding `Job` record (status `pending`) into MongoDB for each new document.

### Python worker (`python/ingester/`)

`IngestionService.poll_and_process()` finds all eligible `Job` docs with status `pending`, then delegates each to `_process_job()`, which marks the job `processing`, loads the linked `PdfInfo`, calls `Ingester.ingest()`, and marks the job/document `completed` or retries/fails on error (max 3 attempts).

`Ingester.ingest()` (in `ingester.py`):

1. Downloads the PDF from `PdfInfo.url` via httpx
2. Converts to Markdown with pymupdf4llm
3. Splits into chunks with `MarkdownTextSplitter` (langchain, 1000 chars / 200 overlap)
4. Generates embeddings via `GeminiClient.embed_chunks()` — batch `embedContent` call to `gemini-embedding-2` at 768 dimensions, task type `RETRIEVAL_DOCUMENT`
5. Stores `{text, embedding, publishTime}` documents in the vector collection

`GeminiClient` (`gemini_client.py`) wraps the `google-genai` SDK. Uses [Beanie](https://beanie-odm.dev/) as the async MongoDB ODM.

### .NET API (query path only)

`POST /query` receives a `Query` with a `Question` string (minimal API, no controller prefix).

1. `AiService.GenerateAnswerAsync`:
   - Embeds the question via `EmbeddingClient.GenerateQuestionEmbeddingAsync` — single `embedContent` call to `gemini-embedding-2` at 768 dimensions
   - Retrieves top chunks via `ChunkService.PerformVectorQueryAsync` — `$vectorSearch` aggregation against MongoDB (cosine similarity)
   - Concatenates retrieved chunk text as context
   - Calls `EmbeddingClient.GenerateAnswerAsync` — LLM call to `gemini-2.0-flash` with an F1 steward system prompt
2. The Q&A pair is saved via `QuestionService` → `QuestionRepository`

`VectorDbInitialiserService` exists but is disabled (commented out in `Program.cs`). The vector index must be created manually in MongoDB Atlas.

### Frontend

React components under `src/components/`. Auth state is managed by `AuthProvider`/`useAuth` (`src/context/AuthContext.tsx`, Firebase Google OAuth, `user: User | null | undefined`). The `Chat` component renders the conversation UI and sends questions to `POST /query` via `src/api/queryClient.ts`. `Modal` and `AuthButton` handle the auth flow.

### Test stack

Backend tests use xUnit + NSubstitute + AutoFixture + FluentAssertions. Frontend uses vitest. Tests are in `FormulaChatApi/FormulaChatApi.Tests/`.

## Learning

When any foundational software engineering concept comes up in conversation — distributed systems, databases, consistency models, design patterns, etc. — automatically invoke the `learn-concept` skill to capture it. Check `.claude/learning/INDEX.md` first to avoid duplicates. Notes are stored in `.claude/learning/concepts/`.
Python tests use unittest

All tests should follow the Arrange-Act-Assert pattern unless it is not appropriate

### Code Style

All Python methods should have a docstring to briefly explain what the method does. It should not specify if a method could raise an exception.

Always use type annotations on function parameters and return types (e.g., `def get(self, id: str) -> Document:`).

In C# files, private members must appear after all public members.

Test names that assert an exception is thrown must always include the specific exception type (e.g., `ThrowsInvalidOperationException`, not `ThrowsException`).

### Test Naming and Structure

Use the `unit_of_work_state_under_test_expected_behaviour` format for test names in snake_case (e.g., `test_get_valid_id_returns_document`, `test_update_invalid_id_raises_attribute_error`). Clear test names eliminate the need for docstrings.

Organize test logic into Arrange/Act/Assert sections with blank lines between them:
```python
async def test_get_valid_id_returns_document(base_repository, mocker):
    # Arrange
    job = make_job(mocker, "doc1")
    base_repository.model.get = mocker.AsyncMock(return_value=job)

    # Act
    result = await base_repository.get("job123")

    # Assert
    assert result == job
```