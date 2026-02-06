# Research: Dice Rolling Engine

**Feature**: 001-dice-engine  
**Date**: 2026-02-06  
**Purpose**: Resolve technical decisions and document best practices for implementation

## Decision 1: Regex Pattern for Dice Expression Parsing

**Context**: Need to parse dice expressions like "2d6+1d4+3", "1d20+5", "d20" (shorthand)

**Decision**: Use a single regex pattern with named capture groups

**Pattern**:

```regex
(?<count>\d*)d(?<sides>\d+)|(?<modifier>[+-]\d+)
```

**Rationale**:

- Named capture groups improve code readability
- Pattern handles both dice groups (NdS) and modifiers (+M/-M)
- Optional count (`\d*`) handles shorthand "d20" → "1d20"
- Global matching extracts all components in order

**Alternatives Considered**:

- **Parser combinator library**: Overkill for simple grammar; adds dependency
- **Manual string parsing**: Error-prone, harder to maintain
- **ANTLR grammar**: Too heavyweight for this use case

**Implementation Notes**:

- Use `Regex.Matches()` for iterating over all tokens
- Compile regex with `RegexOptions.Compiled` for performance
- Validate after parsing (sides > 0, count <= 100, etc.)

---

## Decision 2: Cryptographically Secure Random Number Generation

**Context**: Requirement FR-009 mandates CSPRNG for all dice rolls

**Decision**: Use `System.Security.Cryptography.RandomNumberGenerator`

**Rationale**:

- Built into .NET, no external dependencies
- `RandomNumberGenerator.GetInt32(fromInclusive, toExclusive)` provides uniform distribution
- Thread-safe and suitable for concurrent requests
- Meets security requirements for fair randomness

**Alternatives Considered**:

- **System.Random**: Not cryptographically secure, not suitable for gaming fairness
- **RNGCryptoServiceProvider**: Deprecated in .NET 6+, replaced by RandomNumberGenerator

**Implementation Notes**:

```csharp
public interface IRandomGenerator
{
    int Next(int minValue, int maxValue);
}

public class CryptographicRandomGenerator : IRandomGenerator
{
    public int Next(int minValue, int maxValue)
    {
        return RandomNumberGenerator.GetInt32(minValue, maxValue);
    }
}
```

---

## Decision 3: Clean Architecture Layer Separation

**Context**: User requested Clean Architecture pattern for maintainability and testability

**Decision**: 4-layer architecture with dependency inversion

**Layer Structure**:

1. **Domain** (innermost): Models, business logic, interfaces - no dependencies
2. **Application**: Use cases, DTOs, service interfaces
3. **Infrastructure**: External concerns (CSPRNG, future DB access)
4. **Api** (outermost): Controllers, request/response DTOs, DI configuration

**Rationale**:

- Domain layer has zero external dependencies (pure C#)
- Business logic (parsing, rolling) is isolated and easily testable
- `IRandomGenerator` interface enables mocking in tests
- Follows SOLID principles, especially Dependency Inversion

**Alternatives Considered**:

- **Single project**: Simpler but harder to test and maintain
- **Hexagonal Architecture**: Similar benefits but more complex terminology
- **Vertical Slices**: Good for larger apps, overkill for dice engine

---

## Decision 4: Testing Strategy with Mocked Random

**Context**: Constitution requires deterministic tests; random numbers must be mockable

**Decision**: Interface-based dependency injection for IRandomGenerator

**Testing Approach**:

```csharp
// Arrange - predictable "random" sequence
var mockRandom = new Mock<IRandomGenerator>();
mockRandom.SetupSequence(r => r.Next(1, 7))
    .Returns(3)
    .Returns(5);

var roller = new DiceRoller(mockRandom.Object);

// Act
var result = roller.Roll(new DiceExpression("2d6"));

// Assert
result.IndividualRolls.Should().BeEquivalentTo([3, 5]);
result.Total.Should().Be(8);
```

**Rationale**:

- Tests are 100% deterministic and repeatable
- Can test edge cases (all 1s, all max rolls)
- Statistical distribution tests use real CSPRNG with large sample sizes

---

## Decision 5: Advantage/Disadvantage Implementation

**Context**: Roll twice, take higher (advantage) or lower (disadvantage)

**Decision**: Apply advantage/disadvantage to the raw die result, add modifiers after

**Algorithm**:

```
1. Parse expression → get primary dice group + modifiers
2. If advantage/disadvantage:
   a. Roll the expression twice
   b. Compare subtotals (before modifiers)
   c. Select higher (advantage) or lower (disadvantage)
3. Apply modifiers to selected result
4. Return both rolls for transparency
```

**Rationale**:

- Matches D&D 5e rules (advantage applies to die, not total)
- Returning both rolls allows players to see what they missed
- Modifiers only apply once (not doubled)

---

## Decision 6: Error Handling Strategy

**Context**: FR-010 requires clear error messages for invalid input

**Decision**: Custom exception types with structured error information

**Error Types**:

- `DiceExpressionParseException`: Invalid syntax
- `DiceValidationException`: Valid syntax but invalid values (0 sides, >100 dice)

**API Response Format**:

```json
{
  "error": {
    "code": "INVALID_EXPRESSION",
    "message": "Invalid dice expression syntax",
    "details": {
      "expression": "2dd6",
      "position": 2,
      "expected": "number of sides"
    }
  }
}
```

---

## Decision 7: API Design for Rolling Endpoint

**Context**: Need RESTful endpoint for dice rolling

**Decision**: POST /api/v1/dice/roll with expression in request body

**Rationale**:

- POST is appropriate for stateless "action" endpoints (not CRUD)
- Body allows complex expressions without URL encoding issues
- Consistent with REST principle for non-idempotent operations

**Endpoint Design**:

```
POST /api/v1/dice/roll
Content-Type: application/json

{
  "expression": "2d6+1d4+3",
  "mode": "normal"  // or "advantage" or "disadvantage"
}
```

---

## Dependencies Summary

| Package                               | Version | Purpose                     |
| ------------------------------------- | ------- | --------------------------- |
| Microsoft.AspNetCore.OpenApi          | 10.0.x  | OpenAPI generation          |
| Swashbuckle.AspNetCore                | 7.x     | Swagger UI                  |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.x  | EF Core PostgreSQL provider |
| xUnit                                 | 2.x     | Testing framework           |
| Moq                                   | 4.x     | Mocking framework           |
| FluentAssertions                      | 7.x     | Assertion library           |

## Open Questions (None)

All technical decisions resolved. Ready for Phase 1 design.
