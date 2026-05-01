# Development Assessment Customer Registration and Onboarding System

This repository contains a customer registration and onboarding system with:

- `backend/api` - ASP.NET Core API using EF Core and SQLite.
- `customer-app` - React + TypeScript app built with Vite.
- `tests` - xUnit tests for the backend domain and application logic.

## Prerequisites

Install the following before running the projects:

- .NET SDK 10
- Node.js and npm
- EF Core CLI tools

Install the EF Core CLI once if it is not already installed:

```bash
dotnet tool install --global dotnet-ef
```

## Restore Dependencies

From the repository root:

```bash
dotnet restore development_assessment.slnx
```

For the customer app:

```bash
cd customer-app
npm install
```

## Run the Backend API

From the repository root:

```bash
dotnet run --project backend/api/api.csproj
```

The API runs at:

```text
http://localhost:5179
```

In development, the OpenAPI document and Scalar API reference are available at:

```text
http://localhost:5179/openapi/v1.json
http://localhost:5179/scalar/v1
```

The API base path used by the frontend is:

```text
http://localhost:5179/api/v1
```

## Run the Customer App

Open a second terminal and run:

```bash
cd customer-app
npm run dev
```

Vite will print the local frontend URL, usually:

```text
http://localhost:5173
```

The app uses `http://localhost:5179/api/v1` by default. To point it to a different API URL, set `VITE_API_BASE_URL` before starting Vite.

Examples:

PowerShell:

```powershell
$env:VITE_API_BASE_URL="http://localhost:5179/api/v1"
npm run dev
```

Bash:

```bash
VITE_API_BASE_URL=http://localhost:5179/api/v1 npm run dev
```

## Run Tests

From the repository root:

```bash
dotnet test development_assessment.slnx
```

## Build Projects

Build the backend and test projects:

```bash
dotnet build development_assessment.slnx
```

Build the customer app:

```bash
cd customer-app
npm run build
```

Preview the production frontend build:

```bash
npm run preview
```

## Database and Migrations

The API uses SQLite with the database file stored at:

```text
backend/database/customer.db
```

Apply existing migrations from the repository root:

```bash
dotnet ef database update --project backend/api/api.csproj
```

When modifying the database model, create migrations in:

```text
backend/api/infrastructure/efcore/migrations
```

Example:

```bash
dotnet ef migrations add MigrationName --project backend/api/api.csproj --output-dir infrastructure/efcore/migrations
```
