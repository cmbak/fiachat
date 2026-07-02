## Context

`EmbeddingClient` currently implements `IEmbeddingClient`, which declares two unrelated methods: `GenerateQuestionEmbeddingAsync` (HTTP call to the Gemini REST API) and `GenerateAnswerAsync` (Gemini SDK via `Google.GenAI`). Combining them in one class forces both concerns to live together and prevents testing them independently.

`ChunkRepository` creates its own `MongoClient` in the constructor, which means the database dependency cannot be injected — making the class untestable without a real MongoDB connection.

`ChunkServiceTests` exists but never instantiates `ChunkService` or calls any method on it, so it tests nothing and should be deleted.

## Goals / Non-Goals

**Goals:**
- Split `EmbeddingClient` into two classes with separate interfaces (`IEmbeddingClient`, `IAnswerClient`)
- `AiService` receives both interfaces via constructor injection
- `ChunkRepository` accepts `IMongoDatabase` via constructor injection; `Program.cs` registers it
- Add `AiServiceTests` covering orchestration logic and error paths
- Add `EmbeddingClientTests` using a fake `HttpMessageHandler`
- Delete `ChunkServiceTests`

**Non-Goals:**
- Integration tests for `ChunkRepository` vector search (future change)
- Changing any observable API behaviour or response contracts
- Unit-testing `AnswerClient` directly (tested at the `AiService` boundary via mocking)

## Decisions

### 1. Provider-agnostic interface names

Use `IEmbeddingClient` / `IAnswerClient` rather than `IGeminiEmbeddingClient` / `IGeminiAnswerClient`.

`AiService` does not care which provider implements these — naming after capability keeps the abstraction honest and avoids leaking infrastructure detail into the service layer.

### 2. Do not unit-test `AnswerClient` directly

`AnswerClient.GenerateAnswerAsync` instantiates the `Google.GenAI.Client` internally with no interface to mock against. Wrapping the SDK just to enable unit tests adds indirection with no production benefit.

All meaningful paths (null response, exception propagation, prompt wiring) are verified through `AiServiceTests` by mocking `IAnswerClient`.

### 3. Test `EmbeddingClient` via fake `HttpMessageHandler`

`EmbeddingClient` already uses `IHttpClientFactory`, giving a clean seam. A fake `HttpMessageHandler` controls the HTTP response in tests without any real network calls. This covers response parsing, exception on non-success status, and request shape.

### 4. Inject `IMongoDatabase` into `ChunkRepository`

Register `IMongoDatabase` as a singleton in `Program.cs` (built from `RagDbSettings`). `ChunkRepository` receives it via constructor. This keeps the DI graph consistent and enables future integration tests to substitute a test database instance.

## Risks / Trade-offs

- **DI misconfiguration at startup** — moving `MongoClient` construction to `Program.cs` means a bad connection string fails at startup rather than on first use. This is actually preferable (fail-fast), but worth noting.
- **`AnswerClient` untested at unit level** — an incorrect prompt template or wrong model name won't be caught by unit tests. Acceptable given the complexity of wrapping the SDK; contract is enforced by the integration/manual test path.
