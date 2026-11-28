using static DSA.Utils;

namespace DSA.LeetCode.BinarySearch;

public static class BinarySearchExample
{
    public static void Run()
    {
        Header("Search Insert Position");
        Print(BinarySearchSolution.SearchInsert([1, 3, 5, 6], 5));
        Print(BinarySearchSolution.SearchInsert([1, 3, 5, 6], 2));
        Print(BinarySearchSolution.SearchInsert([1, 3, 5, 6], 7));
    }
}
