# C360 AI Chatbot Service

An Azure Bot Framework v4 conversational assistant for the C360 platform. It combines LUIS-based
language understanding, QnA/FAQ handling, and a configurable "Flow" engine for multi-step
conversation dialogs (API calls, file uploads, template generation) backed by Cosmos DB, Azure SQL,
Blob Storage, and Redis.

## Architecture

The solution (`src/C360.AI/COE.AI.sln`) is organized into layered project groups:

- **Bot** (`Bot/C360.AI.Bot`) — the ASP.NET Core web app hosting the Bot Framework adapter,
  dialogs, controllers, and adaptive cards. This is the deployable entry point.
- **Flow** (`Flow/*`) — the conversation engine: intents, message resolution, dialog steps
  (`Steps/ApiRequest`, `Steps/FileUpload`, `Steps/TemplateGeneration`), and a repository layer for
  loading flow definitions.
- **Services** (`Services/*`, `Services/Azure/*`) — integrations with Azure Cognitive Services:
  LUIS (`COE.AI.Services.Azure.LUIS`) for language understanding and QnA Maker
  (`COE.AI.Services.Azure.QnA`) for FAQ answers.
- **Infra** (`Infra/*`) — persistence and cross-cutting infrastructure: SQL/EF Core data access,
  Cosmos DB, Blob Storage, Redis caching, and a SQL Server database project
  (`Infra/DB/COE.AI.Infra.DB.SQL`).
- **Common** (`Common/*`) — shared contracts, models, extensions, and exceptions used across
  layers.
- **COE.AI.Patcher** — a standalone console utility for one-off data patches (e.g. seeding
  conversation flow definitions).

Each area follows a Contracts / Core (or concrete) / Tests split, e.g.
`COE.AI.Flow.Contracts` defines interfaces consumed by `COE.AI.Flow.Core` and implemented
services, with matching `*.Tests` projects.

## Prerequisites

- [.NET Core SDK](https://dotnet.microsoft.com/download) — the Bot project targets `netcoreapp3.1`;
  CI builds with .NET 7.
- An Azure subscription with:
  - A [LUIS](https://www.luis.ai) app (language understanding)
  - A QnA Maker/FAQ resource
  - Cosmos DB, Azure SQL, Blob Storage, and Redis Cache instances
- [Bot Framework Emulator](https://github.com/microsoft/BotFramework-Emulator/releases) for local
  testing.

## Configuration

Configuration lives in `appsettings.json` / `appsettings.UAT.json` under
`src/C360.AI/Bot/C360.AI.Bot/`. All secrets are placeholders (`<set-via-environment-or-user-secrets>`)
and must be supplied via environment variables or [.NET user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)
— **do not commit real credentials**. Values you'll need to provide:

```json
{
  "MicrosoftAppId": "Bot Framework app ID",
  "MicrosoftAppPassword": "Bot Framework app password",
  "LuisAppId": "LUIS app ID",
  "LuisAPIKey": "LUIS subscription key",
  "LuisAPIHostName": "LUIS region endpoint",
  "BlobConnectionString": "Azure Storage connection string",
  "Cosmos": { "ConnectionString": "Cosmos DB connection string" },
  "Redis": { "ConnectionString": "Redis connection string" }
}
```

## Running locally

```bash
cd src/C360.AI/Bot/C360.AI.Bot
dotnet run
```

Then connect with Bot Framework Emulator to `http://localhost:3978/api/messages`.

## Build & test

```bash
# build the whole solution
dotnet build src/C360.AI/COE.AI.sln --configuration Release

# run all tests
dotnet test src/C360.AI/COE.AI.sln

# run a single test project
dotnet test src/C360.AI/Flow/COE.AI.Flow.Tests/COE.AI.Flow.Tests.csproj
```

## CI/CD

GitHub Actions (`.github/workflows/tests.yml`) builds and publishes the Bot project on pushes to
`master`, `dev`, `uat`, and `prod`, then deploys to the corresponding Azure Web App
(`ggchatbotwebapp`, `c360-bot-uat`, `ggbot-prod`) via the reusable action in
`.github/actions/deploy`.

## Data patches

`COE.AI.Patcher` is a console app for running one-off data seeding/migration patches (e.g. creating
conversation flow definitions in Cosmos DB). Run it directly with `dotnet run` from its project
directory, pointing it at the target environment's connection strings.
