using DSA.LeetCode.BinarySearch;

namespace DSA.Tests.LeetCode.BinarySearch;

public class BinarySearchSolutionTests
{
    /// <summary>
    /// https://leetcode.com/problems/search-insert-position/
    /// </summary>
    [Theory]
    [InlineData(new[] { 1, 3, 5, 6 }, 5, 2)]
    [InlineData(new[] { 1, 3, 5, 6 }, 2, 1)]
    [InlineData(new[] { 1, 3, 5, 6 }, 7, 4)]
    [InlineData(new[] { 1, 3, 5, 6 }, 0, 0)]
    [InlineData(new[] { 1 }, 1, 0)]
    public void SearchInsert_WithVariousTargets_ReturnsIndexOrInsertPosition(int[] nums, int target, int expected)
    {
        Assert.Equal(expected, BinarySearchSolution.SearchInsert(nums, target));
    }
}
