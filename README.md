# SyndicPlatform

SyndicPlatform is a full-featured Clean Architecture residence management platform built with .NET 8.

## Architecture

The project strictly follows the cleanly separated Domain-Driven Design (Clean Architecture):

- **Syndic.Domain**: Enterprise-wide entities and repository interfaces (`ApplicationUser`, `Payment`, `MaintenanceIssue`, etc.)
- **Syndic.Shared**: Data Transfer Objects (DTOs) facilitating safe state traversal across HTTP requests.
- **Syndic.Infrastructure**: Entity Framework Core implementation, DbContext management, Firebase Multicast integrations, and PBKDF2 cryptography configurations securely.
- **Syndic.API**: The robust RESTful HTTP endpoints implementing partitioned RateLimiting globally alongside centralized generic exception middleware filtering stack trace bleed.
- **Syndic.Tests**: Essential validation automation driven exclusively utilizing `xUnit` and `Moq`.

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB or dedicated instance)

### Installation

1. Clone the repository natively.
```bash
git clone https://github.com/your-username/SyndicPlatform.git
cd SyndicPlatform
```

2. Establish securely your localized environmental variables.
DO NOT hard-code secure variables inside your staging JSON. It's recommended measuring tokens via `user-secrets`:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\mssqllocaldb;Database=SyndicPlatformDb;Trusted_Connection=True;" --project Syndic.API
dotnet user-secrets set "AppSettings:Token" "YOUR_SUPER_SECRET_BYTE_KEY_GENERATED_RANDOMLY" --project Syndic.API
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..." --project Syndic.API
```

3. Re-apply Entity Framework Migrations
```bash
dotnet ef database update --project Syndic.Infrastructure --startup-project Syndic.API
```

4. Restore dependencies and launch locally:
```bash
dotnet build
dotnet run --project Syndic.API
```

## Security Configurations Applied
- Global rate-limiting isolating excessive requests statically to `100/min`.
- Generic internal server error catchers explicitly returning structured JSON responses avoiding crash trace exposure natively.
- Token refresh pipeline storing hashed `RefreshTokens` inside SQL databases evaluating timestamp tracking elegantly avoiding memory vulnerabilities.
- Strong regex annotations structurally bound forcing uppercase/symbol character requirements on Resident accounts permanently. 

## Testing
To run the global `xUnit` mapping processes against logic:
```bash
dotnet test
```
