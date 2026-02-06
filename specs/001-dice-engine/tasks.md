# Tasks: Dice Rolling Engine

**Input**: Design documents from `/specs/001-dice-engine/`  
**Prerequisites**: plan.md ✅, spec.md ✅, research.md ✅, data-model.md ✅, contracts/ ✅

**Tests**: Tests are REQUIRED per constitution principle III (Testability).

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3, US4)
- Include exact file paths in descriptions

## Path Conventions

Based on plan.md Clean Architecture structure:

- Domain: `src/TextAdventure.Domain/`
- Application: `src/TextAdventure.Application/`
- Infrastructure: `src/TextAdventure.Infrastructure/`
- API: `src/TextAdventure.Api/`
- Domain Tests: `tests/TextAdventure.Domain.Tests/`
- API Tests: `tests/TextAdventure.Api.Tests/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and solution structure

- [x] T001 Create solution and project structure per plan.md using `dotnet new sln` and `dotnet new webapi/classlib`
- [x] T002 Configure project references (Domain → Application → Infrastructure → Api) per Clean Architecture
- [x] T003 [P] Add NuGet packages: Swashbuckle.AspNetCore to Api, Moq/FluentAssertions/xUnit to test projects
- [x] T004 [P] Configure .editorconfig and code style settings for C# 12

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Domain Models

- [x] T005 [P] Create RollMode enum (Normal, Advantage, Disadvantage) in src/TextAdventure.Domain/Models/RollMode.cs
- [x] T006 [P] Create DiceGroup value object (Count, Sides, validation) in src/TextAdventure.Domain/Models/DiceGroup.cs
- [x] T007 [P] Create DiceExpression entity (RawExpression, DiceGroups, Modifier) in src/TextAdventure.Domain/Models/DiceExpression.cs
- [x] T008 [P] Create DiceGroupResult value object (Group, IndividualRolls, Subtotal) in src/TextAdventure.Domain/Models/DiceGroupResult.cs
- [x] T009 [P] Create RollResult entity (Expression, Mode, GroupResults, Total, etc.) in src/TextAdventure.Domain/Models/RollResult.cs

### Domain Interfaces & Base Services

- [x] T010 Create IRandomGenerator interface in src/TextAdventure.Domain/Interfaces/IRandomGenerator.cs
- [x] T011 Create IDiceExpressionParser interface in src/TextAdventure.Domain/Interfaces/IDiceExpressionParser.cs
- [x] T012 Create IDiceRoller interface in src/TextAdventure.Domain/Interfaces/IDiceRoller.cs
- [x] T013 Create IDiceService interface in src/TextAdventure.Application/Services/IDiceService.cs

### Infrastructure

- [x] T014 Implement CryptographicRandomGenerator (using RandomNumberGenerator.GetInt32) in src/TextAdventure.Infrastructure/Services/CryptographicRandomGenerator.cs

### API Foundation

- [x] T015 [P] Create RollDiceRequest DTO (expression, mode) in src/TextAdventure.Api/DTOs/RollDiceRequest.cs
- [x] T016 [P] Create RollDiceResponse DTO (expression, mode, groups, modifier, total, etc.) in src/TextAdventure.Api/DTOs/RollDiceResponse.cs
- [x] T017 [P] Create ValidateExpressionRequest DTO in src/TextAdventure.Api/DTOs/ValidateExpressionRequest.cs
- [x] T018 [P] Create ValidateExpressionResponse DTO in src/TextAdventure.Api/DTOs/ValidateExpressionResponse.cs
- [x] T019 [P] Create ErrorResponse DTO (code, message, details) in src/TextAdventure.Api/DTOs/ErrorResponse.cs
- [x] T020 Configure DI container in src/TextAdventure.Api/Program.cs with service registrations
- [x] T021 Configure global exception handling middleware for DiceExpressionParseException and DiceValidationException
- [x] T022 Configure Swagger/OpenAPI generation in Program.cs

### Exception Types

- [x] T023 [P] Create DiceExpressionParseException in src/TextAdventure.Domain/Exceptions/DiceExpressionParseException.cs
- [x] T024 [P] Create DiceValidationException in src/TextAdventure.Domain/Exceptions/DiceValidationException.cs

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - Roll Simple Dice (Priority: P1) 🎯 MVP

**Goal**: Parse and roll basic dice expressions like "2d6", "1d20", "d20"

**Independent Test**: Submit "2d6" and receive 2 individual rolls (1-6 each) and a total (2-12)

### Tests for User Story 1

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [x] T025 [P] [US1] Unit tests for DiceExpressionParser (simple patterns) in tests/TextAdventure.Domain.Tests/DiceExpressionParserTests.cs
- [x] T026 [P] [US1] Unit tests for DiceRoller with mocked IRandomGenerator in tests/TextAdventure.Domain.Tests/DiceRollerTests.cs
- [x] T027 [P] [US1] Unit tests for DiceService simple roll flow in tests/TextAdventure.Domain.Tests/DiceServiceTests.cs

### Implementation for User Story 1

- [x] T028 [US1] Implement DiceExpressionParser.Parse() for simple "NdS" and "dS" patterns using regex in src/TextAdventure.Domain/Services/DiceExpressionParser.cs
- [x] T029 [US1] Implement DiceRoller.Roll() for single DiceGroup (uses IRandomGenerator) in src/TextAdventure.Domain/Services/DiceRoller.cs
- [x] T030 [US1] Implement DiceService orchestrating parser + roller in src/TextAdventure.Application/Services/DiceService.cs
- [x] T031 [US1] Create DiceController with POST /api/v1/dice/roll endpoint in src/TextAdventure.Api/Controllers/DiceController.cs
- [x] T032 [US1] Add input validation for expression length and format in DiceController
- [x] T033 [US1] Verify tests pass and endpoint returns correct response for "2d6", "1d20", "d20"

**Checkpoint**: User Story 1 complete - can roll simple dice expressions and receive individual rolls + total

---

## Phase 4: User Story 2 - Roll Dice with Modifiers (Priority: P2)

**Goal**: Support modifiers like "1d20+5" or "2d6-2"

**Independent Test**: Submit "1d20+5" and receive roll (1-20) plus 5 in total (6-25)

### Tests for User Story 2

- [x] T034 [P] [US2] Unit tests for parser with positive modifiers (+M) in tests/TextAdventure.Domain.Tests/DiceExpressionParserTests.cs
- [x] T035 [P] [US2] Unit tests for parser with negative modifiers (-M) in tests/TextAdventure.Domain.Tests/DiceExpressionParserTests.cs
- [x] T036 [P] [US2] Unit tests for roller applying modifiers (including minimum 0 rule) in tests/TextAdventure.Domain.Tests/DiceRollerTests.cs

### Implementation for User Story 2

- [x] T037 [US2] Extend DiceExpressionParser regex to capture modifiers (?<modifier>[+-]\d+) in src/TextAdventure.Domain/Services/DiceExpressionParser.cs
- [x] T038 [US2] Extend DiceRoller.Roll() to apply modifier to total (with floor of 0) in src/TextAdventure.Domain/Services/DiceRoller.cs
- [x] T039 [US2] Verify tests pass and endpoint returns correct response for "1d20+5", "2d6-2"

**Checkpoint**: User Story 2 complete - can roll dice with positive/negative modifiers

---

## Phase 5: User Story 3 - Parse Complex Expressions (Priority: P3)

**Goal**: Support multiple dice groups like "2d6+1d4+3"

**Independent Test**: Submit "2d6+1d4+3" and receive rolls for 2d6, rolls for 1d4, total with +3

### Tests for User Story 3

- [x] T040 [P] [US3] Unit tests for parser with multiple dice groups in tests/TextAdventure.Domain.Tests/DiceExpressionParserTests.cs
- [x] T041 [P] [US3] Unit tests for roller aggregating multiple DiceGroupResults in tests/TextAdventure.Domain.Tests/DiceRollerTests.cs

### Implementation for User Story 3

- [x] T042 [US3] Extend DiceExpressionParser to extract multiple dice groups using Regex.Matches() in src/TextAdventure.Domain/Services/DiceExpressionParser.cs
- [x] T043 [US3] Extend DiceRoller to iterate DiceGroups and aggregate results in src/TextAdventure.Domain/Services/DiceRoller.cs
- [x] T044 [US3] Ensure response includes separate DiceGroupResult for each group in src/TextAdventure.Api/Controllers/DiceController.cs
- [x] T045 [US3] Verify tests pass and endpoint returns correct response for "2d6+1d4+3", "1d20+2d6+5"

**Checkpoint**: User Story 3 complete - can roll complex multi-group expressions

---

## Phase 6: User Story 4 - Roll with Advantage/Disadvantage (Priority: P4)

**Goal**: Support advantage (roll twice, take higher) and disadvantage (roll twice, take lower)

**Independent Test**: Submit "1d20" with mode "advantage" and receive both rolls with higher selected

### Tests for User Story 4

- [x] T046 [P] [US4] Unit tests for advantage mode (selects higher roll) in tests/TextAdventure.Domain.Tests/DiceServiceTests.cs
- [x] T047 [P] [US4] Unit tests for disadvantage mode (selects lower roll) in tests/TextAdventure.Domain.Tests/DiceServiceTests.cs
- [x] T048 [P] [US4] Unit tests verifying both rolls are returned with selectedRoll indicator in tests/TextAdventure.Domain.Tests/DiceServiceTests.cs

### Implementation for User Story 4

- [x] T049 [US4] Extend DiceService to handle RollMode.Advantage (roll twice, compare, select higher) - implemented in DiceRoller
- [x] T050 [US4] Extend DiceService to handle RollMode.Disadvantage (roll twice, compare, select lower) - implemented in DiceRoller
- [x] T051 [US4] Ensure RollResult includes SelectedRoll and AlternateTotal for adv/disadv modes
- [x] T052 [US4] Update DiceController to accept and pass mode parameter from request
- [x] T053 [US4] Verify tests pass and endpoint correctly handles "1d20+5" with advantage/disadvantage

**Checkpoint**: User Story 4 complete - full advantage/disadvantage mechanics working

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Validation endpoint, documentation, and cleanup

- [x] T054 [P] Create POST /api/v1/dice/validate endpoint in src/TextAdventure.Api/Controllers/DiceController.cs
- [x] T055 [P] Add minPossible/maxPossible calculation to ValidateExpressionResponse
- [x] T056 [P] Add API integration tests for /dice/roll and /dice/validate in tests/TextAdventure.Api.Tests/DiceControllerTests.cs
- [x] T057 [P] Add XML documentation comments to all public APIs
- [x] T058 Verify OpenAPI spec matches contracts/openapi.yaml via Swagger output
- [x] T059 Run quickstart.md validation - verify all curl examples work
- [x] T060 Final code cleanup and remove any TODO comments

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - start immediately
- **Foundational (Phase 2)**: Depends on Setup - **BLOCKS all user stories**
- **User Story 1 (Phase 3)**: Depends on Foundational
- **User Story 2 (Phase 4)**: Depends on Foundational (can parallel with US1 if separate developers)
- **User Story 3 (Phase 5)**: Depends on Foundational (extends parser from US1/US2)
- **User Story 4 (Phase 6)**: Depends on Foundational (extends service)
- **Polish (Phase 7)**: Depends on all user stories complete

### User Story Independence

| Story    | Can Start After      | Dependencies on Other Stories        |
| -------- | -------------------- | ------------------------------------ |
| US1 (P1) | Phase 2 Foundational | None - MVP standalone                |
| US2 (P2) | Phase 2 Foundational | Extends US1 parser (modifier regex)  |
| US3 (P3) | Phase 2 Foundational | Extends US1/US2 parser (multi-group) |
| US4 (P4) | Phase 2 Foundational | Uses service, independent of parsing |

### Parallel Opportunities

**Phase 2 Foundational:**

```bash
# Can run in parallel:
T005, T006, T007, T008, T009  # All domain models
T015, T016, T017, T018, T019  # All DTOs
T023, T024                     # Exception types
```

**Within Each User Story:**

```bash
# US1 tests can run in parallel:
T025, T026, T027

# US2 tests can run in parallel:
T034, T035, T036

# US3 tests can run in parallel:
T040, T041

# US4 tests can run in parallel:
T046, T047, T048
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (**CRITICAL - blocks all stories**)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Test with "2d6", "1d20", "d20"
5. Can deploy/demo MVP at this point

### Incremental Delivery

| Increment  | Stories               | Value Delivered                            |
| ---------- | --------------------- | ------------------------------------------ |
| MVP        | US1                   | Basic dice rolling with individual results |
| +Modifiers | US1 + US2             | Character bonuses/penalties                |
| +Complex   | US1 + US2 + US3       | Multi-dice expressions                     |
| Full       | US1 + US2 + US3 + US4 | Complete dice engine with advantage        |

---

## Summary

| Phase                    | Task Count | Parallel Tasks |
| ------------------------ | ---------- | -------------- |
| Phase 1: Setup           | 4          | 2              |
| Phase 2: Foundational    | 20         | 12             |
| Phase 3: US1 (P1) 🎯 MVP | 9          | 3              |
| Phase 4: US2 (P2)        | 6          | 3              |
| Phase 5: US3 (P3)        | 6          | 2              |
| Phase 6: US4 (P4)        | 8          | 3              |
| Phase 7: Polish          | 7          | 4              |
| **Total**                | **60**     | **29**         |

**Suggested MVP Scope**: Complete through Phase 3 (User Story 1) - 33 tasks total
