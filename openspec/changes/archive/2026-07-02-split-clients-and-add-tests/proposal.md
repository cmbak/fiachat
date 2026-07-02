## Why

`EmbeddingClient` currently mixes two unrelated concerns — HTTP-based embedding generation and Gemini SDK-based answer generation — making each harder to test in isolation. `ChunkRepository` also creates its own `MongoClient` internally, preventing dependency injection and making the class untestable. This change separates responsibilities and adds the missing unit tests.

## What Changes

- Split `EmbeddingClient` into `EmbeddingClient : IEmbeddingClient` (HTTP only) and `AnswerClient : IAnswerClient` (Gemini SDK only)
- `AiService` receives both `IEmbeddingClient` and `IAnswerClient` via injection
- Refactor `ChunkRepository` to accept `IMongoDatabase` via constructor injection instead of creating `MongoClient` internally
- Register `IMongoDatabase` as a singleton in `Program.cs`
- Add `AiServiceTests` covering the orchestration logic and error paths
- Add `EmbeddingClientTests` using a fake `HttpMessageHandler`
- Delete the broken `ChunkServiceTests` (never instantiated the class under test)

## Capabilities

### New Capabilities

- `embedding-client`: HTTP-based question embedding — sends `embedContent` request and parses the response
- `answer-client`: LLM-based answer generation via Gemini SDK

### Modified Capabilities

- `ai-query-logging`: `AiService` dependency surface changes — now takes `IEmbeddingClient` and `IAnswerClient` separately instead of a combined `IEmbeddingClient`

## Impact

- `FormulaChatApi/FormulaChatApi/Clients/` — new `AnswerClient.cs` and `IAnswerClient.cs`; existing `EmbeddingClient.cs` and `IEmbeddingClient.cs` trimmed to HTTP only
- `FormulaChatApi/FormulaChatApi/Services/AI/AiService.cs` — updated constructor
- `FormulaChatApi/FormulaChatApi/Services/ChunkRepository/ChunkRepository.cs` — constructor refactored
- `FormulaChatApi/FormulaChatApi/Program.cs` — DI registrations updated
- `FormulaChatApi/FormulaChatApi.Tests/` — `ChunkServiceTests.cs` deleted; `AiServiceTests.cs` and `EmbeddingClientTests.cs` added
