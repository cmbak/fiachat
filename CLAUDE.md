# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

FIA Chat is a RAG-powered chatbot for querying historical F1 steward decisions. The pipeline has three distinct stages handled by separate services:

1. **Python scraper (cron job)** — scrapes FIA for new documents, writes `PdfInfo` + `Job` records to MongoDB
2. **Python worker** — polls MongoDB for pending jobs, downloads and chunks PDFs, generates embeddings, stores vectors in MongoDB Atlas Vector Search
3. **.NET API + Angular frontend** — handles user queries: embeds the question, retrieves relevant chunks via vector search, generates an answer via Gemini

## Repository Structure

- `FormulaChatApi/` — ASP.NET Core 8.0 Web API (query path only)
- `frontend/` — Angular 20 SPA with Firebase Auth and Tailwind CSS v4
- `python/ingester/` — Python worker that processes pending ingestion jobs

## Commands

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
npm start        # ng serve — dev server on http://localhost:4200
npm test         # vitest
npm run build    # production build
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

### Python worker (`python/ingester/ingester.py`)

`Ingester.poll_pending_jobs()` finds all `Job` docs with status `pending`, marks each `processing`, loads the linked `PdfInfo`, then calls `ingest()`:

1. Downloads the PDF from `PdfInfo.url` via httpx
2. Converts to Markdown with pymupdf4llm
3. Splits into chunks with `MarkdownTextSplitter` (langchain)
4. **TODO**: generate embeddings and store in the vector collection

Uses [Beanie](https://beanie-odm.dev/) as the async MongoDB ODM.

### .NET API (query path only)

`POST /api/ai/query` receives a `Query` with a `Question` string.

1. `AIService.GenerateAnswerAsync`:
   - Embeds the question via `GeminiClient.GenerateQuestionEmbeddingAsync` — single `embedContent` call to `gemini-embedding-2` at 768 dimensions
   - Runs a `$vectorSearch` aggregation against MongoDB (exact search, top 5 docs, cosine similarity)
   - Concatenates retrieved chunk text as context
   - Calls `GeminiClient.GenerateAnswerAsync` — LLM call to `gemini-3-flash` with an F1 steward system prompt
2. The Q&A pair is saved via `QuestionService` → `QuestionRepository`

On startup, `VectorDbInitialiserService` (hosted service) creates and polls for a MongoDB Atlas `vector_index` (cosine, 1024 dimensions) to be ready. This will error if the index already exists — expected on subsequent restarts (currently not handled).

The `POST /api/ai/create` endpoint and the `PublishedDocumentsService` / `EmbeddingGeneratorService` classes in .NET are superseded by the Python pipeline and should be removed.

### Frontend

Standalone Angular components. Auth state is managed by `AuthService` (Firebase Google OAuth, `BehaviorSubject<User | null | undefined>`). The `ChatComponent` renders the conversation UI; sending messages (`sendMessage()`) is not yet implemented. The `ModalComponent` and `AuthButtonComponent` handle the auth flow.

### Test stack

Backend tests use xUnit + NSubstitute + AutoFixture + FluentAssertions. Frontend uses vitest. Tests are in `FormulaChatApi/FormulaChatApi.Tests/`.

## Learning

When any foundational software engineering concept comes up in conversation — distributed systems, databases, consistency models, design patterns, etc. — automatically invoke the `learn-concept` skill to capture it. Check `.claude/learning/INDEX.md` first to avoid duplicates. Notes are stored in `.claude/learning/concepts/`.
Python tests use unittest

All tests should follow the Arrange-Act-Assert pattern unless it is not appropriate

### Code Style

All Python methods should have a docstring to briefly explain what the method does. It should not specify if a method could raise an exception.

Always use type annotations on function parameters and return types (e.g., `def get(self, id: str) -> Document:`).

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