using DSA.Algorithm.SortAlgorithm;
using DSA.LeetCode.ArrayAndString;
using DSA.LeetCode.Backtracking;
using DSA.LeetCode.BinarySearch;
using DSA.LeetCode.DynamicProgramming;
using DSA.LeetCode.Hashing;
using DSA.LeetCode.Heap;
using DSA.LeetCode.LinkedList;
using DSA.LeetCode.StackAndQueue;
using DSA.LeetCode.TreesAndGraphs;
using DSA.Playground;

namespace DSA;

// Every runnable demo, keyed by the name given to:  dotnet run --project src/DSA -- <name>
public static class Demos
{
    public static IReadOnlyDictionary<string, Action> All { get; } = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase)
    {
        ["playground"] = ConsoleApp.Run,
        ["sort"] = SortDemo.Run,
        ["array"] = ArrayAndStringExample.Run,
        ["hashing"] = HashingExample.Run,
        ["linked-list"] = LinkedListExample.Run,
        ["stack-queue"] = StackAndQueueExample.Run,
        ["tree-dfs"] = TreesAndGraphsExample.RunDfs,
        ["tree-bfs"] = TreesAndGraphsExample.RunBfs,
        ["bst"] = TreesAndGraphsExample.RunBinarySearchTree,
        ["graph-dfs"] = TreesAndGraphsExample.RunGraphDfs,
        ["graph-bfs"] = TreesAndGraphsExample.RunGraphBfs,
        ["heap"] = HeapExample.Run,
        ["binary-search"] = BinarySearchExample.Run,
        ["dp"] = DynamicProgrammingExample.Run,
        ["backtracking"] = BacktrackingExample.Run,
    };
}
