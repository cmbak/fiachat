## 1. Split EmbeddingClient

- [x] 1.1 Rename `GenerateAnswerAsync` out of `IEmbeddingClient` — create `IAnswerClient` interface with `GenerateAnswerAsync(string question, string context, bool docFound)`
- [x] 1.2 Create `AnswerClient : IAnswerClient` containing the Gemini SDK logic moved from `EmbeddingClient`, including the Polly retry pipeline
- [x] 1.3 Strip `EmbeddingClient` down to HTTP-only — remove `GenerateAnswerAsync` and add Polly retry for 429, 503, 502 status codes

## 2. Update AiService

- [x] 2.1 Update `AiService` constructor to take `IEmbeddingClient` and `IAnswerClient` separately
- [x] 2.2 Replace `embeddingClient.GenerateAnswerAsync` call with `answerClient.GenerateAnswerAsync`
- [x] 2.3 Update `IAiService` if needed and verify callers compile

## 3. Refactor ChunkRepository

- [x] 3.1 Change `ChunkRepository` constructor to accept `IMongoDatabase` instead of creating `MongoClient` internally
- [x] 3.2 Register `IMongoDatabase` as a singleton in `Program.cs` (build from `RagDbSettings` connection string and database name)
- [x] 3.3 Register `IAnswerClient` / `AnswerClient` in `Program.cs`

## 4. Add AiServiceTests

- [x] 4.1 Delete `ChunkServiceTests.cs`
- [x] 4.2 Create `AiServiceTests` with mocks for `IEmbeddingClient`, `IChunkService`, and `IAnswerClient`
- [x] 4.3 Test happy path: embedding → vector search → answer returned
- [x] 4.4 Test null vector query result throws `Exception`
- [x] 4.5 Test null answer from `IAnswerClient` throws `InvalidOperationException`
- [x] 4.6 Test `GetTextFromDocs` wiring — chunks joined with `"\n\n---\n\n"` and passed to `IAnswerClient`
- [x] 4.7 Test `docFound` flag — `true` when chunks returned, `false` when empty list

## 5. Add EmbeddingClientTests

- [x] 5.1 Create a fake `HttpMessageHandler` helper that returns a configurable `HttpResponseMessage`
- [x] 5.2 Test successful response: returns correct `float[]` parsed from JSON
- [x] 5.3 Test request shape: POST sent with task-prefixed question in body
- [x] 5.4 Test non-transient non-2xx response throws `HttpRequestException`
- [x] 5.5 Test retry on 429 — request retried up to 3 times before throwing `HttpRequestException`
- [x] 5.6 Test retry on 503 — request retried up to 3 times before throwing `HttpRequestException`
- [x] 5.7 Test retry on 502 — request retried up to 3 times before throwing `HttpRequestException`
- [x] 5.8 Test empty embedding values in response throws `InvalidOperationException`
