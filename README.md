# ChatWithPDF
.NET 10 Clean Architecture RAG API. Domain → no dependencies; Application → Domain; Infrastructure implements Application ports; WebApi composes them.

## Setup
Provision Azure OpenAI chat and embedding deployments and Azure AI Search. Create the search index using search-index.json (adjust dimensions to match embedding deployment). Set environment variables AzureOpenAI__Endpoint, AzureOpenAI__Key, AzureOpenAI__Embedding, AzureOpenAI__Chat, Search__Endpoint, Search__Key, Search__Index. Never commit secrets.

Run dotnet build ChatWithPDF.slnx, dotnet test ChatWithPDF.slnx, dotnet run --project WebApi --urls http://localhost:5000.

Upload: curl -F file=@sample.pdf http://localhost:5000/api/documents

Ask: curl -H 'Content-Type: application/json' -d '{"text":"What is the document about?"}' http://localhost:5000/api/documents/DOCUMENT_ID/ask

Illustrative response (not executed): {"answer":"The document describes RAG (page 1).","pages":[1]}

Prototype only: no authentication or tenant isolation; do not expose publicly. Scanned PDFs need OCR, not implemented. Index writes are synchronous and partial writes may remain on failure. Build, tests and actual screenshot pending.
