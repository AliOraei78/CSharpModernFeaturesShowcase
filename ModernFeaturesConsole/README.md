# C# Modern Features Showcase - Records & C#

A clean console application demonstrating key modern C# features, with a focus on **records**, **init-only properties**, **with-expression**, **primary constructors**, and **record structs**.

## Features Demonstrated

### Positional Records
- Concise syntax with automatic property generation (`get; init;` by default).
- Built-in value-based equality, ToString, and deconstruction.

### Init-only Properties
- Properties that can only be set during object creation or with `with` expression.
- Ensures immutability after construction.

### With-expression
- Immutable object updates (functional-style copying).
- Custom update methods like `WithUpdatedAge`, `WithNewAvailability`, and `Move`.

### Primary Constructors
- Simplified record syntax for positional parameters.
- Used in record inheritance (e.g., `EmployeeRecord` inheriting from `Person`).

### Value-based Equality
- Automatic equality comparison based on property values (even in inherited records).

### Record Structs

- `record struct` for value-type immutable data.
- Automatic equality, ToString, with-expression.
- Manual performance comparison with regular struct (faster equality, better ToString).

## Project Structure
