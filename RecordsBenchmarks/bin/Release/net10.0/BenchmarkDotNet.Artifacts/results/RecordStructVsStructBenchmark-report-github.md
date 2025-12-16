```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.7171/25H2/2025Update/HudsonValley2)
Intel Core i9-14900HX 2.20GHz, 1 CPU, 32 logical and 24 physical cores
.NET SDK 10.0.100
  [Host]     : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3


```
| Method                 | Mean       | Error     | StdDev    | Gen0      | Allocated  |
|----------------------- |-----------:|----------:|----------:|----------:|-----------:|
| Create_Structs         | 8,031.4 μs | 118.31 μs | 110.67 μs | 1273.4375 | 24000000 B |
| Create_RecordStructs   |   177.9 μs |   0.65 μs |   0.60 μs |         - |          - |
| Equality_Structs       | 4,415.4 μs |  88.23 μs | 154.52 μs | 2546.8750 | 48000000 B |
| Equality_RecordStructs |   177.3 μs |   0.93 μs |   0.87 μs |         - |          - |
