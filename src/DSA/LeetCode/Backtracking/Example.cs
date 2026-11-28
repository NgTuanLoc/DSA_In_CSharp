using static DSA.Utils;

namespace DSA.LeetCode.Backtracking;

public static class BacktrackingExample
{
    public static void Run()
    {
        Header("Generation");
        Print(Generation.Permute([1, 2, 3]));
        Print(Generation.Subsets([1, 2, 3]));
        Print(Generation.Combine(4, 2));
    }
}
