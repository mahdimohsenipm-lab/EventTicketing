# Ticket — Event Booking API

A practical learning project for building an event-ticketing backend with ASP.NET Core. The goal is to strengthen backend development skills by applying clean code, modular design, database modeling, and common application-development practices.

> **Project status:** In development. Features, APIs, and architecture may change as the project evolves.

## Goals

- Practice building RESTful APIs with ASP.NET Core.
- Apply a **Modular Monolith** architecture and keep business areas separated.
- Model events, ticket types, reservations, and payments.
- Work with Entity Framework Core and SQL Server.
- Learn validation, authentication, authorization, database constraints, and performance fundamentals.

## Technology

- C# / ASP.NET Core
- .NET 9 (target framework may change as the project evolves)
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity (Identity module)
- Git and GitHub

## Current domain direction

The initial domain is an event-booking system:

- **Event:** event information and capacity.
- **TicketType:** ticket categories and quantities for an event (for example, Standard and VIP).
- **Reservation:** a customer's reservation.
- **ReservationItem:** the ticket type, quantity, and price snapshot within a reservation.
- **Payment:** payment information and its status.
- **Ticket:** the confirmed ticket record after successful payment.

The design is still evolving. Not every item above necessarily has a completed implementation yet.

## Repository structure

The solution is organized around modules and shared building blocks. The exact structure may change during development.

```text
Ticket/
├── src/
│   ├── BuildingBlocks/
│   └── Modules/
│       ├── Identity/
│       ├── Event/
│       ├── Reservation/
│       └── Payment/
├── tests/
├── .gitignore
├── README.md
└── Ticket.sln
```

If your actual solution uses different project or folder names, update this tree to match the repository.

## Getting started

### Prerequisites

- A compatible .NET SDK for the solution's target framework.
- SQL Server (LocalDB, Developer, or another accessible SQL Server instance).
- Visual Studio or another C#/.NET IDE.

### 1. Clone the repository

```bash
git clone https://github.com/<your-github-username>/EventTicketing.git
cd EventTicketing
```

### 2. Configure local settings securely

Do **not** put real passwords, production connection strings, JWT signing keys, or API secrets in committed configuration files.

For local development, use .NET User Secrets for the relevant startup project:

```bash
dotnet user-secrets init --project <path-to-startup-project>
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-local-connection-string>" --project <path-to-startup-project>
```

If the application uses a different connection-string key, replace `DefaultConnection` with the key expected by the code.

You can also provide settings through environment variables. For example:

```powershell
$env:ConnectionStrings__DefaultConnection = "<your-local-connection-string>"
```

A safe example configuration can be kept in `appsettings.example.json`. Copy the required non-secret structure into your local configuration, then supply secrets through User Secrets or environment variables.

### 3. Restore and build

From the solution directory:

```bash
dotnet restore
dotnet build
```

### 4. Apply database migrations

After configuring the correct startup and DbContext projects, apply the migrations using the command appropriate to the solution. Example:

```bash
dotnet ef database update --project <data-project> --startup-project <startup-project>
```

The project may require different project names or a specific DbContext name. Check the solution before running this command.

### 5. Run the API

```bash
dotnet run --project <path-to-api-project>
```

## Configuration and secrets

The repository should contain only safe configuration examples. Keep machine-specific and sensitive values out of Git.

Recommended approach:

- Commit `appsettings.json` only if it contains safe defaults and placeholders, never real secrets.
- Keep `appsettings.Development.json`, `appsettings.Production.json`, and other environment-specific local settings out of Git.
- Use .NET User Secrets for local development.
- Use environment variables or a secret manager for deployment.
- If a secret has ever been committed, removing it from the latest commit is not enough: rotate/revoke it, then clean the Git history if necessary.

## Contributing

This is currently a personal learning project. Suggestions, issue reports, and constructive feedback are welcome.

Before opening a pull request:

1. Build the solution.
2. Run the available tests.
3. Do not include secrets, local database files, IDE state, or build output.
4. Keep changes focused and explain the reason for them.

## License

No license has been added yet. Until a license is added, the repository should not be assumed to grant permission to reuse, modify, or distribute its contents.
