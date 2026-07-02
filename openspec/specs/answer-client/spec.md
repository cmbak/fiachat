## ADDED Requirements

### Requirement: Answer generation via LLM
The system SHALL generate an answer to a user question by calling an LLM with the question, retrieved context documents, and a flag indicating whether relevant documents were found.

#### Scenario: Successful answer generation
- **WHEN** `GenerateAnswerAsync` is called with a question, context, and `docFound` flag
- **THEN** the LLM is called and the generated text is returned as a string

#### Scenario: Null response from LLM
- **WHEN** the LLM returns a null or empty response
- **THEN** an `InvalidOperationException` is thrown

### Requirement: Retry on LLM server errors
The system SHALL automatically retry LLM calls on server errors using exponential backoff with jitter, up to 3 retry attempts.

#### Scenario: Retry on server error
- **WHEN** the LLM call raises a server error
- **THEN** the request is retried up to 3 times with exponential backoff before failing

### Requirement: F1 steward system prompt
The system SHALL use a system prompt that identifies the assistant as an unbiased provider of historical F1 stewarding decisions, instructs it to weight context documents heavily, and requires a disclaimer when no relevant documents were found.

#### Scenario: Disclaimer when no documents found
- **WHEN** `docFound` is `false`
- **THEN** the generated answer is prefixed with a short disclaimer indicating no relevant FIA documents were found
