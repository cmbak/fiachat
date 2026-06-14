## Why

The backend lacks visibility into the AI query processing pipeline. Currently, there are no logs tracking the flow through `/api/ai/query`, making it difficult to debug issues, monitor performance, or understand what happens at each step. Adding structured logging at key points will enable better observability and faster issue resolution.

## What Changes

- Inject `ILogger<T>` into `AIController`, `AIService`, and `QuestionService`
- Add Info-level logging at each major step of the query pipeline:
  - Query received (with input question)
  - Answer generated (with response)
  - Question-answer pair saved to history
- Log internal steps within services:
  - Question embedding generation
  - Vector database query
  - Document retrieval
  - Answer generation from LLM
  - Q&A insertion to MongoDB

## Capabilities

### New Capabilities
- `ai-query-logging`: Complete visibility into the `/api/ai/query` route execution with Info-level logs at each processing step

### Modified Capabilities
<!-- No existing capabilities are having their requirements changed -->

## Impact

- **Code**: Modified `AIController.cs`, `AIService.cs`, `QuestionService.cs` (add logger injection and log statements)
- **APIs**: No API changes (logging is internal)
- **Dependencies**: None (ASP.NET Core ILogger is built-in)
- **Systems**: Logs will appear in application output/aggregation service
