# ChatWithPDF
.NET 10 Clean Architecture RAG API. Domain → no dependencies; Application → Domain; Infrastructure implements Application ports; WebApi composes them.


## Solution structure

```text
ChatWithPDF/
├── Domain/          # Chunk entity
├── Application/     # RAG orchestration and interfaces
├── Infrastructure/  # PDF extraction, Azure integrations
├── WebApi/          # Controllers and dependency injection
├── Tests/           # Unit tests
├── ChatWithPDF.slnx
└── search-index.json
```

## Clean Architecture

```mermaid
flowchart TD
    Client[API Client] --> WebApi[Web API]
    WebApi --> Application[Application / RAG]
    WebApi --> Infrastructure[Infrastructure / DI]
    Infrastructure --> Application
    Application --> Domain[Domain]
    Infrastructure --> Domain
    Infrastructure --> PDF[PDF extraction]
    Infrastructure --> OpenAI[Azure OpenAI]
    Infrastructure --> Search[Azure AI Search]
    Tests[Unit Tests] --> Application
```

## RAG data flow

```mermaid
flowchart LR
    Upload[Upload PDF] --> Extract[Extract page text]
    Extract --> Chunk[Chunk text]
    Chunk --> Embed[Generate embeddings]
    Embed --> Index[Azure AI Search]
    Question[Ask question] --> QEmbed[Question embedding]
    QEmbed --> Retrieve[Document-filtered vector search]
    Index --> Retrieve
    Retrieve --> Context[Relevant chunks]
    Context --> Chat[Azure OpenAI chat]
    Question --> Chat
    Chat --> Answer[Answer and page references]
```

## Setup
Provision Azure OpenAI chat and embedding deployments and Azure AI Search. Create the search index using search-index.json (adjust dimensions to match embedding deployment). Set environment variables AzureOpenAI__Endpoint, AzureOpenAI__Key, AzureOpenAI__Embedding, AzureOpenAI__Chat, Search__Endpoint, Search__Key, Search__Index. Never commit secrets.

Run dotnet build ChatWithPDF.slnx, dotnet test ChatWithPDF.slnx, dotnet run --project WebApi --urls http://localhost:5000.

Upload: curl -F file=@sample.pdf http://localhost:5000/api/documents

Ask: curl -H 'Content-Type: application/json' -d '{"text":"What is the document about?"}' http://localhost:5000/api/documents/DOCUMENT_ID/ask

Illustrative response (not executed): {"answer":"The document describes RAG (page 1).","pages":[1]}

Prototype only: no authentication or tenant isolation; do not expose publicly. Scanned PDFs need OCR, not implemented. Index writes are synchronous and partial writes may remain on failure. Build, tests and actual screenshot pending.

## Sample API response image

Illustrative mockup only; not a live Azure API execution or verified test result.

![Illustrative ChatWithPDF API response](docs/images/sample-api-response.svg)

## Swagger UI
Run locally with `ASPNETCORE_ENVIRONMENT=Development dotnet run --project WebApi --urls http://localhost:5000` and open http://localhost:5000/swagger. Swagger is enabled only in Development.
