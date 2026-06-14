## Context

The `/api/ai/query` route processes user questions through multiple services:
1. `AIController.Query()` receives the request
2. `AIService.GenerateAnswerAsync()` orchestrates answer generation by calling Gemini embedding API and vector database
3. `QuestionService.InsertQuestionAsync()` persists the Q&A pair to MongoDB

Currently, only the controller has a logger injected but doesn't use it. No visibility exists into what happens at each step. Adding structured logging throughout will help developers debug issues, understand performance bottlenecks, and monitor the system in production.

The codebase already uses ASP.NET Core's built-in dependency injection container in `Program.cs`, so logging can be integrated using standard `ILogger<T>` injection.

## Goals / Non-Goals

**Goals:**
- Provide step-by-step visibility into the `/api/ai/query` route execution
- Log at each major processing step with relevant context (inputs/outputs)
- Use only Info-level logs (no Debug/Warn for now)
- Ensure all dependencies throughout the call chain are observable

**Non-Goals:**
- Structured/JSON logging (using simple string interpolation)
- Performance metrics or timing measurements
- Logging other routes or services outside the query path
- Custom logger abstractions or middleware

## Decisions

### Decision 1: Inject ILogger<T> directly into each service
**Approach:** Add `ILogger<ServiceName>` parameter to constructor of `AIController`, `AIService`, and `QuestionService`

**Rationale:** 
- ASP.NET Core's DI container automatically resolves `ILogger<T>` without configuration
- Each service can log its own concerns contextually
- Simple and follows framework conventions

**Alternatives considered:**
- Create a custom `IQueryLogger` abstraction — Too much boilerplate for test logging
- Use static logger or service locator — Couples code to logger, harder to test
- Use only controller-level logging — Loses visibility into lower-level operations

### Decision 2: Log at entry and completion of each service method
**Approach:** Add `LogInformation()` calls at the start and end of key methods

**Rationale:**
- Provides clear trace of execution flow
- Lightweight (only Info level)
- Easy to follow in log output: "Generating embedding..." → "...completed"

### Decision 3: Include relevant method inputs/outputs in log messages
**Approach:** Log the question in controller, answer in controller, document count in AIService, etc.

**Rationale:**
- Provides context for debugging without detailed structured logging
- Helps trace data through the pipeline
- Not sensitive (already logging question anyway)

## Risks / Trade-offs

**Risk:** Logger not registered in DI container → Injection fails
- **Mitigation:** ASP.NET Core registers `ILogger<T>` by default; verify in Program.cs that `builder.Services.AddControllers()` is present (it is)

**Risk:** Logging adds minor performance overhead
- **Mitigation:** Info logs are minimal; only added at major steps, not in loops. Acceptable for development/debugging use case

**Risk:** Too many log entries make output verbose
- **Mitigation:** Starting with only Info level. Can add filtering in configuration if needed later

## Migration Plan

1. Update `AIService` constructor to inject `ILogger<AIService>`
2. Add log calls at key points in `GenerateAnswerAsync()`
3. Update `QuestionService` constructor to inject `ILogger<QuestionService>`
4. Add log calls in `InsertQuestionAsync()`
5. Update `AIController` to use existing logger in `Query()` method
6. Test the query route and verify logs appear

No database migrations or breaking changes. Logging is additive only.
