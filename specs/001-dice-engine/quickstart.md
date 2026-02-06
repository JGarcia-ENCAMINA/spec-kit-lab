# Quickstart: Dice Rolling Engine

**Feature**: 001-dice-engine  
**Date**: 2026-02-06

## Prerequisites

- .NET 10 SDK
- PostgreSQL (optional, for future roll history)
- Visual Studio Code or Visual Studio 2024

## Project Setup

### 1. Create Solution Structure

```bash
# Create solution
dotnet new sln -n TextAdventure

# Create projects (Clean Architecture layers)
dotnet new webapi -n TextAdventure.Api -o src/TextAdventure.Api
dotnet new classlib -n TextAdventure.Application -o src/TextAdventure.Application
dotnet new classlib -n TextAdventure.Domain -o src/TextAdventure.Domain
dotnet new classlib -n TextAdventure.Infrastructure -o src/TextAdventure.Infrastructure

# Create test projects
dotnet new xunit -n TextAdventure.Domain.Tests -o tests/TextAdventure.Domain.Tests
dotnet new xunit -n TextAdventure.Api.Tests -o tests/TextAdventure.Api.Tests

# Add projects to solution
dotnet sln add src/TextAdventure.Api
dotnet sln add src/TextAdventure.Application
dotnet sln add src/TextAdventure.Domain
dotnet sln add src/TextAdventure.Infrastructure
dotnet sln add tests/TextAdventure.Domain.Tests
dotnet sln add tests/TextAdventure.Api.Tests
```

### 2. Configure Project References

```bash
# Domain has no dependencies (innermost layer)

# Application references Domain
dotnet add src/TextAdventure.Application reference src/TextAdventure.Domain

# Infrastructure references Domain
dotnet add src/TextAdventure.Infrastructure reference src/TextAdventure.Domain

# Api references all layers
dotnet add src/TextAdventure.Api reference src/TextAdventure.Application
dotnet add src/TextAdventure.Api reference src/TextAdventure.Domain
dotnet add src/TextAdventure.Api reference src/TextAdventure.Infrastructure

# Test projects reference their targets
dotnet add tests/TextAdventure.Domain.Tests reference src/TextAdventure.Domain
dotnet add tests/TextAdventure.Api.Tests reference src/TextAdventure.Api
```

### 3. Install NuGet Packages

```bash
# Api project
dotnet add src/TextAdventure.Api package Swashbuckle.AspNetCore

# Infrastructure project (for future PostgreSQL)
dotnet add src/TextAdventure.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL

# Test projects
dotnet add tests/TextAdventure.Domain.Tests package Moq
dotnet add tests/TextAdventure.Domain.Tests package FluentAssertions
dotnet add tests/TextAdventure.Api.Tests package Microsoft.AspNetCore.Mvc.Testing
dotnet add tests/TextAdventure.Api.Tests package FluentAssertions
```

## Running the API

```bash
# From solution root
cd src/TextAdventure.Api
dotnet run

# API available at https://localhost:5001
# Swagger UI at https://localhost:5001/swagger
```

## API Usage Examples

### Roll Simple Dice

```bash
curl -X POST https://localhost:5001/api/v1/dice/roll \
  -H "Content-Type: application/json" \
  -d '{"expression": "2d6"}'
```

**Response:**

```json
{
  "expression": "2d6",
  "mode": "normal",
  "groups": [
    {
      "notation": "2d6",
      "rolls": [3, 5],
      "subtotal": 8
    }
  ],
  "modifier": 0,
  "total": 8
}
```

### Roll with Modifier

```bash
curl -X POST https://localhost:5001/api/v1/dice/roll \
  -H "Content-Type: application/json" \
  -d '{"expression": "1d20+5"}'
```

### Roll Complex Expression

```bash
curl -X POST https://localhost:5001/api/v1/dice/roll \
  -H "Content-Type: application/json" \
  -d '{"expression": "2d6+1d4+3"}'
```

### Roll with Advantage

```bash
curl -X POST https://localhost:5001/api/v1/dice/roll \
  -H "Content-Type: application/json" \
  -d '{"expression": "1d20+5", "mode": "advantage"}'
```

**Response:**

```json
{
  "expression": "1d20+5",
  "mode": "advantage",
  "groups": [
    {
      "notation": "1d20",
      "rolls": [17],
      "subtotal": 17
    }
  ],
  "modifier": 5,
  "total": 22,
  "selectedRoll": 1,
  "alternateTotal": 14
}
```

### Validate Expression

```bash
curl -X POST https://localhost:5001/api/v1/dice/validate \
  -H "Content-Type: application/json" \
  -d '{"expression": "2d6+1d4+3"}'
```

**Response:**

```json
{
  "valid": true,
  "expression": "2d6+1d4+3",
  "groups": [
    { "notation": "2d6", "count": 2, "sides": 6 },
    { "notation": "1d4", "count": 1, "sides": 4 }
  ],
  "modifier": 3,
  "minPossible": 6,
  "maxPossible": 19
}
```

## Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test tests/TextAdventure.Domain.Tests
```

## Development Workflow

1. **Write test first** (following TDD and constitution principles)
2. **Run test** - verify it fails
3. **Implement feature**
4. **Run test** - verify it passes
5. **Refactor** if needed
6. **Update OpenAPI spec** if API changed

## Key Files

| File                                                                        | Purpose                        |
| --------------------------------------------------------------------------- | ------------------------------ |
| `src/TextAdventure.Domain/Services/DiceService.cs`                          | Main dice rolling orchestrator |
| `src/TextAdventure.Domain/Services/DiceExpressionParser.cs`                 | Regex-based expression parser  |
| `src/TextAdventure.Domain/Services/DiceRoller.cs`                           | Executes dice rolls            |
| `src/TextAdventure.Domain/Interfaces/IRandomGenerator.cs`                   | Abstraction for RNG            |
| `src/TextAdventure.Infrastructure/Services/CryptographicRandomGenerator.cs` | CSPRNG implementation          |
| `src/TextAdventure.Api/Controllers/DiceController.cs`                       | REST API endpoints             |

## Troubleshooting

**Port already in use:**

```bash
dotnet run --urls "https://localhost:5002"
```

**SSL certificate issues in development:**

```bash
dotnet dev-certs https --trust
```
