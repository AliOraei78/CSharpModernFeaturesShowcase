```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.7171/25H2/2025Update/HudsonValley2)
Intel Core i9-14900HX 2.20GHz, 1 CPU, 32 logical and 24 physical cores
.NET SDK 10.0.100
  [Host]     : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3


```
| Method           | Mean        | Error       | StdDev      | Median      | Gen0      | Allocated  |
|----------------- |------------:|------------:|------------:|------------:|----------:|-----------:|
| Create_Classes   | 31,108.4 μs | 2,628.01 μs | 7,748.76 μs | 33,834.7 μs | 4187.5000 | 79199920 B |
| Create_Records   | 16,956.4 μs |   189.35 μs |   167.85 μs | 16,950.2 μs | 4187.5000 | 79199920 B |
| Equality_Classes |    176.8 μs |     0.26 μs |     0.22 μs |    176.8 μs |         - |          - |
| Equality_Records |    178.5 μs |     0.50 μs |     0.41 μs |    178.4 μs |         - |          - |
