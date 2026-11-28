namespace DSA.LeetCode.BinarySearch;

public static class BinarySearchSolution
{
    // https://leetcode.com/problems/search-insert-position/
    public static int SearchInsert(int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] == target) return mid;
            if (nums[mid] < target) left = mid + 1;
            else right = mid - 1;
        }

        // Not found: left is now the first index whose value is greater than target.
        return left;
    }
}
