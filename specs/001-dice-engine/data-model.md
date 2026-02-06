# Data Model: Dice Rolling Engine

**Feature**: 001-dice-engine  
**Date**: 2026-02-06  
**Source**: Extracted from [spec.md](spec.md) Key Entities section

## Domain Entities

### RollMode (Enum)

Represents the rolling mode for advantage/disadvantage mechanics.

| Value          | Description                     |
| -------------- | ------------------------------- |
| `Normal`       | Standard roll, single execution |
| `Advantage`    | Roll twice, use higher result   |
| `Disadvantage` | Roll twice, use lower result    |

---

### DiceGroup (Value Object)

Represents a single dice component in an expression (e.g., "2d6").

| Field   | Type | Constraints      | Description             |
| ------- | ---- | ---------------- | ----------------------- |
| `Count` | int  | 0-100, required  | Number of dice to roll  |
| `Sides` | int  | 1-1000, required | Number of sides per die |

**Validation Rules**:

- `Count` must be >= 0 and <= 100
- `Sides` must be >= 1 and <= 1000
- If `Count` is 0, the group contributes 0 to the total

**Examples**:

- `2d6` → Count=2, Sides=6
- `d20` (shorthand) → Count=1, Sides=20
- `0d6` → Count=0, Sides=6 (valid, contributes 0)

---

### DiceExpression (Entity)

A parsed representation of a complete dice roll request.

| Field           | Type              | Constraints             | Description                |
| --------------- | ----------------- | ----------------------- | -------------------------- |
| `RawExpression` | string            | Required, max 200 chars | Original input string      |
| `DiceGroups`    | List\<DiceGroup\> | Required, min 1         | Parsed dice components     |
| `Modifier`      | int               | Optional, default 0     | Sum of all modifiers (+/-) |

**Validation Rules**:

- At least one dice group OR a modifier must be present
- Total dice across all groups must not exceed 100
- Expression must not exceed 200 characters

**Parsing Examples**:
| Expression | DiceGroups | Modifier |
|------------|------------|----------|
| `2d6` | [{2, 6}] | 0 |
| `1d20+5` | [{1, 20}] | +5 |
| `2d6-2` | [{2, 6}] | -2 |
| `2d6+1d4+3` | [{2, 6}, {1, 4}] | +3 |
| `1d8+1d6+1d4` | [{1, 8}, {1, 6}, {1, 4}] | 0 |

---

### DiceGroupResult (Value Object)

The result of rolling a single dice group.

| Field             | Type        | Description                      |
| ----------------- | ----------- | -------------------------------- |
| `Group`           | DiceGroup   | The dice group that was rolled   |
| `IndividualRolls` | List\<int\> | Each die result (length = Count) |
| `Subtotal`        | int         | Sum of IndividualRolls           |

**Invariants**:

- `IndividualRolls.Count == Group.Count`
- Each roll value is in range [1, Group.Sides]
- `Subtotal == IndividualRolls.Sum()`

---

### RollResult (Entity)

The complete outcome of a dice roll request.

| Field            | Type                    | Description                                     |
| ---------------- | ----------------------- | ----------------------------------------------- |
| `Expression`     | DiceExpression          | The parsed expression that was rolled           |
| `Mode`           | RollMode                | Normal, Advantage, or Disadvantage              |
| `GroupResults`   | List\<DiceGroupResult\> | Results for each dice group                     |
| `Modifier`       | int                     | Applied modifier value                          |
| `Total`          | int                     | Final calculated total (minimum 0)              |
| `SelectedRoll`   | int?                    | Which roll was selected (1 or 2) for adv/disadv |
| `AlternateTotal` | int?                    | The other roll's total (for adv/disadv)         |

**Business Rules**:

- `Total = Max(0, Sum(GroupResults.Subtotal) + Modifier)`
- For Advantage/Disadvantage:
  - Both rolls are stored
  - `SelectedRoll` indicates which was chosen (1=first, 2=second)
  - `AlternateTotal` shows what the other roll would have been

---

## Entity Relationships

```
DiceExpression (1) ──────── (*) DiceGroup
       │
       │ parsed into
       ▼
RollResult (1) ──────── (*) DiceGroupResult
       │                        │
       │                        └── references DiceGroup
       │
       └── uses RollMode
```

## State Transitions

The dice engine is stateless - there are no state transitions to track. Each roll is an independent operation.

## Persistence Notes

For MVP, no persistence is required. The dice engine operates statelessly.

Future consideration: Roll history could be stored for:

- Audit logging
- Player statistics
- Replay/verification

If persistence is added:

```sql
CREATE TABLE roll_history (
    id UUID PRIMARY KEY,
    expression VARCHAR(200) NOT NULL,
    mode VARCHAR(20) NOT NULL,
    rolls JSONB NOT NULL,
    total INTEGER NOT NULL,
    rolled_at TIMESTAMPTZ DEFAULT NOW()
);
```
