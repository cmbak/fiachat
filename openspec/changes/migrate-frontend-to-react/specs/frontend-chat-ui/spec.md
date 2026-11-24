## ADDED Requirements

### Requirement: Send a question to the API
The system SHALL let a user type a question into the chat input and submit it to the backend's `POST /query` endpoint.

#### Scenario: User submits a question
- **WHEN** a user types a non-empty question into the chat input and submits it (e.g. clicking "Send" or pressing Enter)
- **THEN** the app sends a `POST /query` request with the question, and the question appears in the message list as the user's own message

#### Scenario: User submits an empty question
- **WHEN** a user attempts to submit the chat input while it is empty or whitespace-only
- **THEN** the app does not send a request and does not add a message to the list

### Requirement: Display the answer
The system SHALL display the answer returned by `POST /query` in the message list once it is received.

#### Scenario: Answer received successfully
- **WHEN** `POST /query` resolves successfully with an answer
- **THEN** the answer is appended to the message list as the system's response, associated with the question that produced it

#### Scenario: Request fails
- **WHEN** `POST /query` fails (network error or non-success response)
- **THEN** the chat UI shows an error state for that message instead of a silent failure, and the user can attempt to send another question

### Requirement: Loading state while awaiting an answer
The system SHALL indicate to the user that a question is being processed while awaiting the `POST /query` response.

#### Scenario: Question is in flight
- **WHEN** a question has been submitted and the response has not yet arrived
- **THEN** the chat UI shows a loading/pending indicator for that exchange, and the input is prevented from submitting a second overlapping question until the first completes
