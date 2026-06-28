## ADDED Requirements

### Requirement: Repositories can be mocked in tests

Repositories SHALL be designed so that they can be completely mocked using `pytest-mock` / `AsyncMock` in unit tests, allowing service logic to be tested without any MongoDB connection.

#### Scenario: Service tested with mocked JobRepository
- **WHEN** IngestionService is instantiated with a mocked JobRepository
- **THEN** all service methods can execute without connecting to MongoDB
- **AND** repository method calls can be verified (assert_called_with, etc.)

#### Scenario: Service tested with mocked PdfInfoRepository
- **WHEN** IngestionService is instantiated with a mocked PdfInfoRepository
- **THEN** all service methods can execute without connecting to MongoDB
- **AND** the mock returns predictable test data

### Requirement: Repository CRUD methods are testable in isolation

Each repository method (get, find, update, create) SHALL be independently testable using mocks or a test database.

#### Scenario: Test get() method in isolation
- **WHEN** JobRepository.get(id) is tested
- **THEN** the method can be verified to call Beanie's Job.get(id)
- **AND** the returned value is correct

#### Scenario: Test find() method with complex filters
- **WHEN** JobRepository.find({"status": "pending", "retry_after": {"$lte": now}}) is tested
- **THEN** the method correctly passes filters to Beanie
- **AND** the returned list is correct

#### Scenario: Test update() method
- **WHEN** JobRepository.update(job_id, {"status": "completed"}) is tested
- **THEN** the document is fetched, fields are updated, and save() is called
- **AND** the updated document is returned

#### Scenario: Test create() method
- **WHEN** JobRepository.create({...}) is tested
- **THEN** a new document is instantiated and persisted

### Requirement: Service business logic is testable without MongoDB

Service logic (retry backoff, status transitions, error handling, polling) SHALL be testable using mocked repositories, requiring no real MongoDB.

#### Scenario: Test retry backoff calculation
- **WHEN** IngestionService handles a failure with attempts=0 and mock repositories
- **THEN** the service correctly calculates retry_after and calls repository.update()
- **AND** no MongoDB connection is used

#### Scenario: Test job isolation during polling
- **WHEN** service polls with one mock job failing and another succeeding
- **THEN** both jobs are processed in sequence
- **AND** the failure is isolated to the first job

#### Scenario: Test status transitions with mocks
- **WHEN** service processes a job with mock repositories
- **THEN** job.status transitions: PENDING → PROCESSING → COMPLETED (or PENDING on retry)
- **AND** pdf_info.status transitions: PENDING_INDEXING → INDEXED
- **AND** all updates are verified via mock call assertions

### Requirement: Tests use Arrange-Act-Assert pattern

All tests for repositories and services SHALL follow the Arrange-Act-Assert pattern with clear setup, execution, and verification phases.

#### Scenario: Test structured clearly
- **WHEN** a test is written
- **THEN** Arrange section sets up mocks and test data
- **AND** Act section calls the method under test
- **AND** Assert section verifies results and mock interactions

### Requirement: Tests avoid duplication (DRY)

Test code for repositories and services SHALL minimize duplication using fixtures, helper functions, and parametrization.

#### Scenario: Parametrized retry tests
- **WHEN** testing retry backoff for multiple attempt counts
- **THEN** a single parametrized test covers attempts=0, 1, 2 with different expected delays
- **AND** no duplicate test code

#### Scenario: Shared fixtures
- **WHEN** multiple tests need a mock JobRepository
- **THEN** a `@pytest.fixture` provides the mock
- **AND** tests use the fixture instead of duplicating mock setup

### Requirement: All tests pass without real MongoDB

The entire test suite (repositories, services, existing ingestion logic) SHALL pass without requiring MongoDB.

#### Scenario: Full test run without MongoDB
- **WHEN** `pytest python/ingester/tests/` is run
- **THEN** all tests pass
- **AND** no MongoDB connection is attempted
- **AND** no test failures due to missing database

#### Scenario: CI/CD runs tests without MongoDB
- **WHEN** tests run in CI/CD pipeline
- **THEN** no MongoDB credentials or connection strings are needed
- **AND** all tests pass reliably
