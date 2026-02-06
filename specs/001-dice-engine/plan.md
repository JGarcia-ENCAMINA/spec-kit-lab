# Implementation Plan: Dice Rolling Engine

**Branch**: `001-dice-engine` | **Date**: 2026-02-06 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/001-dice-engine/spec.md`

## Summary

Build a dice rolling engine that parses standard RPG dice notation (e.g., "2d6+1d4+3"), executes rolls with cryptographically secure random numbers, and supports advantage/disadvantage mechanics. The engine will be implemented as a C# library with ASP.NET Core 10 Web API endpoints, following Clean Architecture with a regex-based expression parser.

## Technical Context

**Language/Version**: C# 12 / .NET 10 (ASP.NET Core 10 Web API)  
**Primary Dependencies**: ASP.NET Core 10, Entity Framework Core 10, System.Security.Cryptography (CSPRNG)  
**Storage**: PostgreSQL (via EF Core) - for future roll history/audit logging  
**Testing**: xUnit with Moq for mocking, FluentAssertions for assertions  
**Target Platform**: Linux server (containerized), cross-platform compatible  
**Project Type**: Web API (backend only for this feature)  
**Performance Goals**: <50ms expression parsing, <200ms API response time (per constitution)  
**Constraints**: <200ms p95 response time, max 100 dice per roll, max 1000 sides per die  
**Scale/Scope**: Single API service, stateless dice rolling (no persistence for MVP)

## Constitution Check

_GATE: Must pass before Phase 0 research. Re-check after Phase 1 design._

| Principle                 | Requirement                                               | Status  | Notes                                                 |
| ------------------------- | --------------------------------------------------------- | ------- | ----------------------------------------------------- |
| I. RESTful Design         | HTTP methods semantic, resource URLs, proper status codes | ✅ PASS | POST /api/v1/dice/roll for stateless action           |
| II. Documentation Clarity | OpenAPI 3.0.1 spec before implementation                  | ✅ PASS | contracts/openapi.yaml to be generated in Phase 1     |
| III. Testability          | Unit tests for all business logic, mock RNG               | ✅ PASS | xUnit tests with injectable IRandomGenerator          |
| IV. Simplicity            | Minimum viable implementation, YAGNI                      | ✅ PASS | Single DiceService, regex parser, no over-engineering |
| V. Performance            | <200ms p95 response time                                  | ✅ PASS | Stateless, in-memory parsing, no DB for MVP           |

**Pre-Phase 0 Gate**: ✅ PASSED - All principles addressed in design approach

## Project Structure

### Documentation (this feature)

```text
specs/001-dice-engine/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output (OpenAPI specs)
│   └── openapi.yaml
└── tasks.md             # Phase 2 output (/speckit.tasks command)
```

### Source Code (Clean Architecture)

```text
src/
├── TextAdventure.Api/                    # Presentation Layer (ASP.NET Core 10 Web API)
│   ├── Controllers/
│   │   └── DiceController.cs
│   ├── DTOs/
│   │   ├── RollDiceRequest.cs
│   │   └── RollDiceResponse.cs
│   ├── Program.cs
│   └── TextAdventure.Api.csproj
│
├── TextAdventure.Application/            # Application Layer (Use Cases)
│   ├── Services/
│   │   └── IDiceService.cs
│   ├── DTOs/
│   │   └── RollResultDto.cs
│   └── TextAdventure.Application.csproj
│
├── TextAdventure.Domain/                 # Domain Layer (Core Business Logic)
│   ├── Models/
│   │   ├── DiceExpression.cs
│   │   ├── DiceGroup.cs
│   │   ├── RollResult.cs
│   │   └── RollMode.cs
│   ├── Services/
│   │   ├── DiceService.cs
│   │   ├── DiceExpressionParser.cs
│   │   └── DiceRoller.cs
│   ├── Interfaces/
│   │   └── IRandomGenerator.cs
│   └── TextAdventure.Domain.csproj
│
└── TextAdventure.Infrastructure/         # Infrastructure Layer
    ├── Services/
    │   └── CryptographicRandomGenerator.cs
    └── TextAdventure.Infrastructure.csproj

tests/
├── TextAdventure.Domain.Tests/           # Unit tests for domain logic
│   ├── DiceExpressionParserTests.cs
│   ├── DiceRollerTests.cs
│   └── DiceServiceTests.cs
├── TextAdventure.Api.Tests/              # Integration tests for API
│   └── DiceControllerTests.cs
└── TextAdventure.Contract.Tests/         # Contract tests against OpenAPI
    └── OpenApiContractTests.cs
```

**Structure Decision**: Clean Architecture with 4 projects (Api, Application, Domain, Infrastructure) to enforce dependency inversion and enable testability. Domain layer contains all dice logic with no external dependencies. Infrastructure provides CSPRNG implementation.

## Complexity Tracking

> No violations - design follows constitution principles

## Post-Phase 1 Constitution Re-Check

_Verification after design documents completed_

| Principle                 | Design Artifact                                  | Verification                                                                  | Status  |
| ------------------------- | ------------------------------------------------ | ----------------------------------------------------------------------------- | ------- |
| I. RESTful Design         | [contracts/openapi.yaml](contracts/openapi.yaml) | POST for roll action, proper status codes (200, 400), resource-oriented paths | ✅ PASS |
| II. Documentation Clarity | [contracts/openapi.yaml](contracts/openapi.yaml) | Complete OpenAPI 3.0.1 spec with schemas, examples, error responses           | ✅ PASS |
| III. Testability          | [research.md](research.md) Decision 4            | IRandomGenerator interface enables mocking, test examples documented          | ✅ PASS |
| IV. Simplicity            | [data-model.md](data-model.md)                   | 4 core entities, single regex pattern, no over-engineering                    | ✅ PASS |
| V. Performance            | [research.md](research.md) Decision 1, 7         | Stateless design, compiled regex, in-memory processing                        | ✅ PASS |

**Post-Design Gate**: ✅ PASSED - All Phase 1 artifacts align with constitution principles

## Generated Artifacts

| Artifact            | Path                                             | Status                      |
| ------------------- | ------------------------------------------------ | --------------------------- |
| Implementation Plan | [plan.md](plan.md)                               | ✅ Complete                 |
| Research Decisions  | [research.md](research.md)                       | ✅ Complete                 |
| Data Model          | [data-model.md](data-model.md)                   | ✅ Complete                 |
| OpenAPI Contract    | [contracts/openapi.yaml](contracts/openapi.yaml) | ✅ Complete                 |
| Quickstart Guide    | [quickstart.md](quickstart.md)                   | ✅ Complete                 |
| Tasks               | tasks.md                                         | ⏳ Pending `/speckit.tasks` |

## Next Steps

Run `/speckit.tasks` to generate the implementation task list based on this plan.
