# DSA.Tests

xUnit tests for the `DSA` project. The folder layout mirrors `src/DSA`, with one test class per source file.

| Folder | Covers |
|--------|--------|
| `Algorithm/` | Linear/binary search, every sort strategy and `SortContext`, Fibonacci |
| `DataStructure/` | `LinkedList`, `BinarySearchTree`, `Heap`, `HashTable` |
| `LeetCode/{Pattern}/` | The solutions in `src/DSA/LeetCode/{Pattern}/` |
| `UtilsTests.cs` | Result formatting used by the demos |
| `DemosTests.cs` | Runs every `Example.cs` demo, so a demo that throws fails the suite |

## Conventions

- Test names follow `MethodName_WithCondition_ExpectedBehavior`, e.g. `CheckPalindrome_WithSimplePalindrome_ReturnsTrue`.
- Arrange / Act / Assert.
- Assert exact values (`Assert.Equal(19, result)`), never just a range such as `result > 0`.
- Use `[Theory]` + `[InlineData]` for several inputs to the same method.
- Trees are built with `Utils.BuildBinaryTree([1, null, 2])`, linked lists with `Utils.BuildLinkedList([1, 2, 3])`.

## Running

```bash
dotnet test                                                   # everything
dotnet test --filter "FullyQualifiedName~TwoPointersTests"    # one class
dotnet test --filter "Name~CheckPalindrome"                   # matching test names
dotnet test --collect:"XPlat Code Coverage"                   # with coverage
```
