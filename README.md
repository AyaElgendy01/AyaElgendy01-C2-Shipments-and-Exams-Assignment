# Shipments and Exams Assignment

Simulation Academy (.NET Diploma, Cycle 1).

## Projects

- `ShipmentManagement` — Part A: Shipment Management (tasks 01-09).
- `ExamManagement` — Part B: Exam Management (tasks 10-18).
- `ShipmentBenchmarks` — Task 19: BenchmarkDotNet comparison of three ways to build the shipment list text.

## How to run

dotnet run --project ShipmentManagement
dotnet run --project ExamManagement
dotnet run --project ShipmentBenchmarks -c Release

## Task 19 — Benchmark results

The operation builds the shipment list text: start empty, add the line `SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late` many times, each on a new line, and return the full text. Printing is not measured.

A: StringConcat — normal string, baseline.
B: Builder — StringBuilder.
C: BuilderWithCapacity — StringBuilder with its full size at the start.

### Library result table

| Method | LineCount | Mean | Error | StdDev | Median | Ratio | RatioSD | Gen0 | Gen1 | Gen2 | Allocated | Alloc Ratio |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| StringConcat | 10 | 523.4 ns | 56.69 ns | 167.16 ns | 424.1 ns | 1.08 | 0.44 | 1.6356 | 0 | 0 | 6.68 KB | 1.00 |
| Builder | 10 | 452.1 ns | 52.03 ns | 153.41 ns | 369.5 ns | 0.93 | 0.40 | 0.8416 | 0 | 0 | 3.44 KB | 0.51 |
| BuilderWithCapacity | 10 | 230.9 ns | 28.33 ns | 83.52 ns | 177.1 ns | 0.48 | 0.21 | 0.5965 | 0 | 0 | 2.44 KB | 0.36 |
| StringConcat | 100 | 46,808.0 ns | 5,385.73 ns | 15,879.96 ns | 36,734.4 ns | 1.09 | 0.47 | 145.4468 | 0 | 0 | 594.14 KB | 1.00 |
| Builder | 100 | 2,332.8 ns | 284.80 ns | 839.73 ns | 1,792.2 ns | 0.05 | 0.02 | 6.5765 | 0 | 0 | 26.88 KB | 0.05 |
| BuilderWithCapacity | 100 | 1,969.3 ns | 222.77 ns | 656.85 ns | 1,522.8 ns | 0.05 | 0.02 | 5.7621 | 0 | 0 | 23.53 KB | 0.04 |
| StringConcat | 1000 | 7,329,339.5 ns | 807,758.74 ns | 2,381,695.04 ns | 5,763,248.0 ns | 1.09 | 0.45 | 16367.1875 | 10367.1875 | 9367.1875 | 58678.85 KB | 1.000 |
| Builder | 1000 | 79,334.7 ns | 909.16 ns | 759.19 ns | 79,081.8 ns | 0.01 | 0.00 | 36.9873 | 36.9873 | 36.9873 | 241.11 KB | 0.004 |
| BuilderWithCapacity | 1000 | 84,861.3 ns | 5,587.31 ns | 14,816.76 ns | 79,190.5 ns | 0.01 | 0.00 | 73.9746 | 73.9746 | 73.9746 | 234.49 KB | 0.004 |

### Ranking — 10 lines (fastest first)

| Rank | Method | Mean |
|---:|---|---:|
| 1 | BuilderWithCapacity | 230.9 ns |
| 2 | Builder | 452.1 ns |
| 3 | StringConcat | 523.4 ns |

### Ranking — 100 lines (fastest first)

| Rank | Method | Mean |
|---:|---|---:|
| 1 | BuilderWithCapacity | 1,969.3 ns |
| 2 | Builder | 2,332.8 ns |
| 3 | StringConcat | 46,808.0 ns |

### Ranking — 1000 lines (fastest first)

| Rank | Method | Mean |
|---:|---|---:|
| 1 | Builder | 79,334.7 ns |
| 2 | BuilderWithCapacity | 84,861.3 ns |
| 3 | StringConcat | 7,329,339.5 ns |

### Winners

| Lines | Fastest | Mean |
|---:|---|---:|
| 10 | BuilderWithCapacity | 230.9 ns |
| 100 | BuilderWithCapacity | 1,969.3 ns |
| 1000 | Builder | 79,334.7 ns |

### Answers

1. With 1000 lines, Builder is the fastest: 79,334.7 ns, about 92 times faster than StringConcat (7,329,339.5 ns).
2. StringConcat uses the most memory and gives the GC the most work: at 1000 lines it allocates 58,678.85 KB, with Gen0 16367.1875, Gen1 10367.1875 and Gen2 9367.1875. This happens because strings cannot change: every += creates a brand-new string and copies all the text built so far, so the old strings become garbage. The bigger the text gets, the more copying each step does, so the work grows fast and the garbage collector has to clean up a lot.
3. The difference between B and C is that C sets the full capacity at the start, so its internal buffer never needs to grow and copy the text again, while B starts small and grows by doubling, copying the text every time it grows. That is why C is faster with 10 lines (230.9 ns vs 452.1 ns) and 100 lines (1,969.3 ns vs 2,332.8 ns). With 1000 lines they are almost the same (medians 79,081.8 ns vs 79,190.5 ns), so the growing cost no longer decides the result.
4. In task 09 I will use BuilderWithCapacity: it is the fastest with 10 and 100 lines, practically tied with Builder at 1000 lines, and it uses the least memory (234.49 KB at 1000 lines).