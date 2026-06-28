# FIA Chat

A RAG-powered chatbot for querying historical F1 steward decisions.

## Quick Start

### Backend

**Windows (PowerShell):**
```powershell
cd FormulaChatApi/FormulaChatApi
dotnet run
```

**Unix (bash):**
```bash
cd FormulaChatApi/FormulaChatApi
dotnet run
```

API runs on `http://localhost:5000`

### Frontend

**Windows (PowerShell):**
```powershell
cd frontend
npm install
npm start
```

**Unix (bash):**
```bash
cd frontend
npm install
npm start
```

Frontend runs on `http://localhost:4200`

## Python Pipeline

### Scraper (Cron Job)

Scrapes the FIA website for new published documents and writes them to MongoDB atomically (`PdfInfo` + `Job` in a single transaction).

Requires `MONGO_URI` environment variable.

**Windows (PowerShell):**
```powershell
cd scraper
$env:MONGO_URI = "mongodb+srv://..."
python cli.py run
```

**Unix (bash):**
```bash
cd scraper
MONGO_URI="mongodb+srv://..." python cli.py run
```

**Cron example (daily at midnight UTC):**
```cron
0 0 * * * cd /app/scraper && MONGO_URI="..." python cli.py run
```

### Worker (Ingester)

Processes pending jobs: downloads PDFs, chunks them, generates embeddings, and stores vectors in MongoDB.

Requires `MONGO_URI`, `MONGO_DB_NAME`, `MONGO_VECTOR_COLLECTION`, and `GEMINI_API_KEY` environment variables.

**Windows (PowerShell):**
```powershell
cd python/ingester
python ingester.py
```

**Unix (bash):**
```bash
cd python/ingester
python ingester.py
```

**Cron example (every 5 minutes):**
```cron
*/5 * * * * cd /app/python/ingester && python ingester.py
```

**What it does:**
1. Polls MongoDB for jobs with status `pending`
2. Downloads the PDF from the `PdfInfo` URL
3. Converts PDF to Markdown
4. Chunks the Markdown using `MarkdownTextSplitter`
5. Generates embeddings via Gemini
6. Stores vectors in the MongoDB vector collection

## MongoDB

The scraper writes `PdfInfo` + `Job` records in a single transaction. **MongoDB must be configured as a replica set** (even single-node) for transactions to work — standalone instances do not support them.

See [CLAUDE.md](CLAUDE.md) for the full data model.

## Configuration

Configure required settings in `appsettings.json` or set as environment variables:
- `Gemini:ApiKey` — API key for embeddings and LLM
- `RagDbSettings:ConnectionString` — MongoDB Atlas connection
- `RagDbSettings:DatabaseName`
- `RagDbSettings:VectorCollectionName` — collection for embedded PDF chunks
- `RagDbSettings:QueryHistoryCollectionName` — collection for Q&A history

For local development, use .NET User Secrets:

**Windows (PowerShell):**
```powershell
dotnet user-secrets set "Gemini:ApiKey" "your-key"
dotnet user-secrets set "RagDbSettings:ConnectionString" "mongodb+srv://..."
```

**Unix (bash):**
```bash
dotnet user-secrets set "Gemini:ApiKey" "your-key"
dotnet user-secrets set "RagDbSettings:ConnectionString" "mongodb+srv://..."
```

## Architecture

**Three-stage pipeline:**

1. **Scraper** (Python cron) — fetches new FIA documents, writes `PdfInfo` + `Job` records to MongoDB
2. **Worker** (Python) — processes pending jobs: downloads PDF, chunks, generates embeddings, stores vectors
3. **API + UI** (.NET + Angular) — accepts queries, retrieves relevant chunks via vector search, generates answers with Gemini

## Testing

**Backend:**

**Windows (PowerShell):**
```powershell
cd FormulaChatApi
dotnet test

# Run a specific test class
dotnet test --filter "FullyQualifiedName~VectorServiceTests"

# Run a specific test method
dotnet test --filter "FullyQualifiedName~AddDocumentAsync_WithNoEmbeddings_ThrowsArgumentException"
```

**Unix (bash):**
```bash
cd FormulaChatApi
dotnet test

# Run a specific test class
dotnet test --filter "FullyQualifiedName~VectorServiceTests"

# Run a specific test method
dotnet test --filter "FullyQualifiedName~AddDocumentAsync_WithNoEmbeddings_ThrowsArgumentException"
```

**Frontend:**

```bash
cd frontend
npm test
```

## Documentation

See [CLAUDE.md](CLAUDE.md) for detailed architecture, data models, and development notes.
