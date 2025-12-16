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

### Record vs Class
- Record: faster equality and ToString generation.
- Similar allocation (both on heap).

### Record Struct vs Regular Struct
- Record struct: automatic value-based equality and with-expression.
- Slightly faster creation and significantly faster equality checks.
- Lower GC pressure in some scenarios.

### Record vs Class Benchmark:

| Method           | Mean        | Error       | StdDev      | Median      | Gen0      | Allocated  |
|----------------- |------------:|------------:|------------:|------------:|----------:|-----------:|
| Create_Classes   | 31,108.4 us | 2,628.01 us | 7,748.76 us | 33,834.7 us | 4187.5000 | 79199920 B |
| Create_Records   | 16,956.4 us |   189.35 us |   167.85 us | 16,950.2 us | 4187.5000 | 79199920 B |
| Equality_Classes |    176.8 us |     0.26 us |     0.22 us |    176.8 us |         - |          - |
| Equality_Records |    178.5 us |     0.50 us |     0.41 us |    178.4 us |         - |          - |

### Record Struct vs Struct Benchmark

| Method                 | Mean       | Error     | StdDev    | Gen0      | Allocated  |
|----------------------- |-----------:|----------:|----------:|----------:|-----------:|
| Create_Structs         | 8,031.4 us | 118.31 us | 110.67 us | 1273.4375 | 24000000 B |
| Create_RecordStructs   |   177.9 us |   0.65 us |   0.60 us |         - |          - |
| Equality_Structs       | 4,415.4 us |  88.23 us | 154.52 us | 2546.8750 | 48000000 B |
| Equality_RecordStructs |   177.3 us |   0.93 us |   0.87 us |         - |          - |

Built with .NET 10 – December 2025