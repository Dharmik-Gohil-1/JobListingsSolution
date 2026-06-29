# Job Listings Solution

## Repository Contents
- **Complete Source Code**: Clean Architecture structure comprising Domain, Application, Infrastructure, API, Umbraco Frontend, and Tests projects.

## How to Run the Project

### Prerequisites
- .NET 9.0 SDK (and optionally .NET 10.0 SDK for the test project if running from CLI).
- Visual Studio 2022 (v17.12+ recommended) or your preferred IDE.
- SQL Server (LocalDB or similar).

### Step-by-Step Instructions
1. **Database Setup**: The API project is configured to automatically run EF Core Migrations and seed mock data on startup using LocalDB. You do not need to run migrations. Just replace connection string with your actual in both projects.
2. **Umbraco Setup (uSync)**: When you run the Umbraco project, you will be prompted to complete a 10-second setup wizard to create an admin account. Once complete, **uSync** will automatically import all Document Types, Data Types, and Content in the background!
3. **Run the project**: Set `multiple startup projects` in the project properties and run. This will launch on `https://localhost:44315` shows page for job listings.
4. **check API**: In browser tab visiti this `'https://localhost:44315/swagger/index.html'` url to check API endpoints.
5. **Run Tests**: Open the Test Explorer in Visual Studio or run `dotnet test` in the `JobListings.Tests` directory to execute the xUnit test suite.

## Architecture & Separation of Concerns
The application follows Clean Architecture principles:
- **Domain**: Pure business entities (e.g., `Job`).
- **Application**: DTOs, Validation (Data Annotations), and Interfaces (`IJobService`, Repositories).
- **Infrastructure**: Data access implementation utilizing a **CQRS-lite** pattern:
  - Commands (Writes) use **Entity Framework Core** for safety and tracking.
  - Queries (Reads) use **Dapper** with optimized multi-queries (e.g., fetching count and paginated datasets simultaneously) for maximum performance.
- **API**: Controllers, Global Exception Handling Middleware, and Dependency Injection setup.
- **Umbraco**: Headless-style consumption of the API using Vanilla JS, with logic abstracted cleanly into a `JobSearchViewComponent`.

## Assumptions Made
1. **CORS Restrictions**: Assumes the frontend and backend are hosted on separate domains/ports locally, requiring an open CORS policy (`AllowAll`) for development purposes.
2. **Authentication**: Assumes the API is publicly accessible for this phase of the project (no JWT or API Key requirements).
3. **Database**: LocalDB is available on the reviewer's machine for the connection string provided in `appsettings.Development.json`.

## Any Limitations
- **In-Memory Caching**: The API currently relies on `IMemoryCache`. In a multi-node, load-balanced production environment, this would cause cache fragmentation across instances.
- **Search Constraints**: The search currently relies on SQL `LIKE` queries. While sufficient for small to medium datasets, performance will degrade on very large tables.
- **UI State**: Pagination and filters are managed purely in JS state and are not currently synced to the URL query string, meaning users cannot bookmark specific search results.

## What I Would Improve If Given Additional Time
1. **Security & Authentication**: Implement OAuth2 or JWT authorization so only authenticated users/admins can access POST/PUT/DELETE endpoints.
2. **Distributed Caching**: Swap `IMemoryCache` for **Redis** (via `IDistributedCache`) to ensure consistency in a horizontally scaled environment.
3. **True CQRS with MediatR**: Refactor the Application layer to use the MediatR library, strictly separating Commands and Queries into individual handler classes to reduce controller bloat.
4. **Full-Text Search Engine**: Integrate Elasticsearch or Azure AI Search for highly performant, typo-tolerant querying instead of SQL `LIKE`.
5. **Server-Side Rendering (SSR)**: Pre-render the first page of jobs using Umbraco's Razor templates for immediate load and maximum SEO, relying on JavaScript only for subsequent client-side filtering.
6. **Automated CI/CD**: Implement GitHub Actions or Azure DevOps pipelines to automate the execution of the xUnit tests and deploy the infrastructure.

**Note**: still if any thing happens or data not add i am attaching sql script here `DatabaseCreationScript.sql` please check this.
Its contain sql table creation script for the jobs table