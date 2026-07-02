## ADDED Requirements

### Requirement: Question embedding via HTTP
The system SHALL generate a question embedding by sending an HTTP POST request to the configured embedding endpoint, returning a `float[]` of 768 dimensions.

#### Scenario: Successful embedding generation
- **WHEN** `GenerateQuestionEmbeddingAsync` is called with a non-empty question
- **THEN** an HTTP POST is sent to the embedding endpoint with the question wrapped in a `Content`/`Part` request body
- **THEN** the response is deserialized and the embedding values returned as `float[]`

#### Scenario: Non-success HTTP response
- **WHEN** the embedding endpoint returns a non-2xx status code that is not a transient error
- **THEN** an `HttpRequestException` is thrown

### Requirement: Retry on transient HTTP errors
The system SHALL automatically retry requests to the embedding endpoint when transient failure status codes are received (429 Too Many Requests, 503 Service Unavailable, 502 Bad Gateway), using exponential backoff with jitter, up to 3 retry attempts.

#### Scenario: Retry on 429
- **WHEN** the embedding endpoint returns 429
- **THEN** the request is retried up to 3 times with exponential backoff before failing

#### Scenario: Retry on 503
- **WHEN** the embedding endpoint returns 503
- **THEN** the request is retried up to 3 times with exponential backoff before failing

#### Scenario: Exhausted retries
- **WHEN** all retry attempts are exhausted
- **THEN** an `HttpRequestException` is thrown

#### Scenario: Empty or null response body
- **WHEN** the embedding endpoint returns a 2xx response with no embedding values
- **THEN** an `InvalidOperationException` is thrown

### Requirement: Task-typed question prompt
The system SHALL prefix the question with a task descriptor before sending it to the embedding endpoint.

#### Scenario: Prompt includes task prefix
- **WHEN** `GenerateQuestionEmbeddingAsync` is called with a question
- **THEN** the request body contains the question prefixed with `"task: question answering | query: "`
