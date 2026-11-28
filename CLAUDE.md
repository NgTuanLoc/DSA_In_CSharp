# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**DSA_In_CSharp** is a Data Structures and Algorithms learning project in C#. It implements core data structures (linked list, binary search tree, heap, hash table), fundamental algorithms (sorting, searching), and LeetCode problems organized by algorithmic pattern (two pointers, sliding window, prefix sum, fast/slow pointers, etc.). Built with .NET 10 and xUnit. `global.json` pins the .NET 10 SDK (newer SDKs on the machine are ignored).

## Architecture

### 1. Core Data Structures (`src/DSA/DataStructure/`)
- **BinarySearchTree.cs** - Unbalanced BST of unique ints with BFS and pre/in/post-order DFS traversals
- **LinkedList.cs** - Singly linked list with head/tail pointers and 0-based `Insert`/`Remove`
- **HashTable.cs** - String-to-string hash table using separate chaining
- **Heap.cs** - Max heap with insert/peek/extract

### 2. Algorithm Implementations

#### Fundamental Algorithms (`src/DSA/Algorithm/`)
- **SortAlgorithm/** - Strategy pattern: `ISortStrategy` with Bubble, Selection, Insertion, Merge, Quick, Radix; `SortContext` swaps them at runtime
- **SearchAlgorithm/** - Linear and binary search (`Search` returns the index, or -1)
- **DynamicProgramming/** - Fibonacci, memoized (top-down) and tabulated (bottom-up)

#### LeetCode Pattern-Based Solutions (`src/DSA/LeetCode/`)
Problems organized by algorithmic pattern, not by difficulty:
- **ArrayAndString/** - Two pointers, sliding window, prefix sum
- **Hashing/** - Checking for existence, counting, more hash map practice
- **LinkedList/** - Fast/slow pointers, list reversal
- **StackAndQueue/** - Stacks, queues, monotonic stacks/deques
- **TreesAndGraphs/** - Tree DFS/BFS, binary search trees, graph DFS/BFS
- **Heap/** - Heap problems and top-K
- **BinarySearch/** - Binary search on sorted arrays
- **DynamicProgramming/** - DP framework and 1D problems (top-down and bottom-up for each)
- **Backtracking/** - Permutations, subsets, combinations
- **Notes/README.md** - Pattern notes and templates

## Common Commands

### Build & Test

```bash
# Build solution
dotnet build

# Build in Release mode (as CI does)
dotnet build --configuration Release

# Run all tests
dotnet test

# Run all tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"
```

### Run Specific Tests

```bash
# Run tests matching a pattern (e.g., all TwoPointers tests)
dotnet test --filter "FullyQualifiedName~TwoPointersTests"

# Run a single test class
dotnet test --filter "FullyQualifiedName~DSA.Tests.LeetCode.ArrayAndString.TwoPointersTests"

# Run tests matching a method name pattern
dotnet test --filter "Name~CheckPalindrome"
```

### Run Console Demos

Every pattern has an `Example.cs` whose demos are live code. Pick one by name (registered in `src/DSA/Demos.cs`):

```bash
dotnet run --project src/DSA -- heap          # one demo
dotnet run --project src/DSA                  # no name = Playground/ConsoleApp.cs
dotnet watch run --project src/DSA -- dp      # re-run the demo on every save
```

Names: `playground`, `sort`, `array`, `hashing`, `linked-list`, `stack-queue`, `tree-dfs`, `tree-bfs`, `bst`, `graph-dfs`, `graph-bfs`, `heap`, `binary-search`, `dp`, `backtracking`. An unknown name prints this list.

Demos print each call next to its result, e.g. `TwoPointers.CheckPalindrome("racecar") => True`, via `Utils.Print` (which uses `[CallerArgumentExpression]`).

## Project Structure

```
src/DSA/
├── Program.cs             # Demo runner (see above)
├── Demos.cs               # Demo name -> Example.Run registry
├── Utils.cs               # Build lists/trees from arrays; Print/Format results
├── DataStructure/         # Core DS implementations
├── Algorithm/
│   ├── SortAlgorithm/     # Sorting strategies + SortContext + SortDemo
│   ├── SearchAlgorithm/   # Linear and binary search
│   └── DynamicProgramming/# Fibonacci
├── LeetCode/              # Pattern-organized problem solutions, one Example.cs per pattern
└── Playground/            # Scratch area (ConsoleApp.Run)

src/DSA.Tests/             # Mirrors src/DSA
├── Algorithm/             # Search, sort (all strategies), Fibonacci
├── DataStructure/         # LinkedList, BinarySearchTree, Heap, HashTable
├── LeetCode/{Pattern}/    # One test class per solution file
├── UtilsTests.cs
└── DemosTests.cs          # Runs every demo so a broken Example.cs fails the build
```

## Key Patterns & Organization

### Adding New LeetCode Solutions

1. **Create the solution** in the pattern folder, `src/DSA/LeetCode/{Pattern}/`. Put the LeetCode URL in a comment above the method.
2. **Add tests** in the parallel folder, `src/DSA.Tests/LeetCode/{Pattern}/`.
3. **Add a demo line** to the pattern's `Example.cs`: `Print(YourClass.YourMethod(input));`. A new `Example.Run` method also needs an entry in `Demos.cs`.

### Code Conventions

- Namespaces follow folders: `DSA.{Folder}.{SubFolder}` (e.g. `DSA.LeetCode.Hashing`), file-scoped.
- Solutions are `static` methods on a `static class` named after the pattern (`TwoPointers.CheckPalindrome`). Classes that mirror LeetCode's stateful `Solution` classes (graph and DP problems) keep state in fields, so use a new instance per input.
- When a problem shows both approaches, the variants sit side by side: `MaxDepth` / `MaxDepthIterative`, `RobDPTopDown` / `RobDPBottomUp`.
- PascalCase names without underscores (test method names are the exception, see below).

### Namespaces (gotcha)

Some namespaces share a name with a type elsewhere: `DSA.LeetCode.Heap` vs the class `DSA.DataStructure.Heap`, `DSA.LeetCode.LinkedList` vs `DSA.DataStructure.LinkedList`, and `DSA.LeetCode.BinarySearch` vs `DSA.Algorithm.SearchAlgorithm.BinarySearch`. Inside those namespaces, refer to the other type through its namespace (e.g. `new DataStructure.Heap()` from `DSA.LeetCode.Heap`).

### Adding Tests

Tests follow xUnit conventions:
- **File naming**: `{ClassUnderTest}Tests.cs`
- **Test naming**: `MethodName_WithCondition_ExpectedBehavior`
- **Structure**: Arrange-Act-Assert (AAA)
- Assert exact expected values (`Assert.Equal(19, result)`), not ranges like `result > 0`.

## Development Guidelines

### Test Coverage

- Target: **80%+** line coverage. CI reports coverage on every PR (60% warning / 80% good) but does not fail the build.
- **Current coverage** (November 2026, 761 tests): line **98.0%** (2,269 / 2,315), branch **95.3%** (1,370 / 1,438)
- Each public method should have test cases for the happy path, edge cases (empty, single element, null), boundary conditions, and error paths.

### Code Organization

- **Files**: keep individual algorithm implementations focused (<400 lines typical)
- **Pattern folders**: group related techniques together (e.g. all two-pointer solutions in ArrayAndString)
- **Helpers**: `Utils.cs` (building inputs and printing results). Solutions themselves do not print.

### Dependencies

- **Testing**: xUnit, coverlet for coverage (versions in `Directory.Packages.props`)
- **Framework**: .NET 10 (`net10.0`, SDK pinned by `global.json`) with implicit usings and nullable reference types enabled
- **No external NuGet packages** for algorithm implementations (educational focus)

## CI/CD Pipeline

GitHub Actions (`.github/workflows/dotnet-ci.yml`):
- Runs on push/PR to master, main, or develop branches
- **Steps**: Build → Test → Coverage → PR comments with results
- **Coverage**: Generates markdown badge and thresholds (60% warning, 80% good)
- **Artifacts**: Test results and coverage reports uploaded

Local mirror:
```bash
# Simulate CI locally
dotnet build --configuration Release && dotnet test --collect:"XPlat Code Coverage"
```

## Common Workflows

### Adding a New Pattern Solution

1. Create solution file in `src/DSA/LeetCode/{Pattern}/`
2. Write test file in `src/DSA.Tests/LeetCode/{Pattern}/`
3. Add a `Print(...)` line to the pattern's `Example.cs`
4. Run tests: `dotnet test --filter "Name~YourTestClass"`
5. Watch the demo: `dotnet run --project src/DSA -- {demo-name}`

### Debugging a Test Failure

```bash
# Run with detailed output
dotnet test --filter "Name~TestName" --logger "console;verbosity=detailed"
```

### Comparing Algorithm Performance

- `dotnet run --project src/DSA -- sort` runs every sort strategy on the same input and prints the elapsed time
- Pattern solutions include comments on time/space complexity

### Expanding Test Coverage

1. **Identify gaps** - Run `dotnet test --collect:"XPlat Code Coverage"` and review the coverage report
2. **Target high-impact areas** - Classes with low coverage and complex algorithms first
3. **Write comprehensive tests**: initial state, core operations (Add, Remove, Insert, Find), edge cases, state transitions, error conditions
4. **Follow naming convention**: `{Method}_{Condition}_{Expected}`, e.g. `Insert_AtPosition0_InsertsAtHead()`
5. **Use AAA pattern**:
   ```csharp
   using DSA.DataStructure;

   [Fact]
   public void Push_ToEmptyList_CreatesHeadAndTail()
   {
       // Arrange
       var list = new LinkedList();

       // Act
       list.Push(10);

       // Assert
       Assert.Equal([10], list.ToList());
   }
   ```
