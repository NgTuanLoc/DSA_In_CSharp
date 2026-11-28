namespace DSA.LeetCode.ArrayAndString;

// Prefix sum: prefix[i] = nums[0] + nums[1] + ... + nums[i], built once in O(n):
//   prefix = [nums[0]]
//   for i in 1..n-1: prefix.append(prefix[i - 1] + nums[i])
// The sum of the subarray nums[i..j] is then prefix[j] - prefix[i] + nums[i], answered in O(1).
public static class PrefixSum
{
    // Example 1: Given an integer array nums, an array queries where queries[i] = [x, y] and an integer limit,
    // return a boolean array that answers each query: true if the sum of the subarray from x to y is less than limit.
    // e.g. nums = [1, 6, 3, 2, 7, 2], queries = [[0, 3], [2, 5], [2, 4]], limit = 13 -> [true, false, true]
    // (the subarray sums are [12, 14, 12]).
    public static List<bool> AnswerQueries(List<int> nums, List<List<int>> queries, int limit)
    {
        List<int> prefix = [nums[0]];
        List<bool> answers = [];

        for (var i = 1; i < nums.Count; i++)
        {
            prefix.Add(nums[i] + prefix[^1]);
        }

        foreach (var query in queries)
        {
            var left = query[0];
            var right = query[1];
            answers.Add(prefix[right] - prefix[left] + nums[left] < limit);
        }

        return answers;
    }

    public static int WaysToSplitArray(List<int> nums)
    {
        // https://leetcode.com/problems/number-of-ways-to-split-array/
        List<int> prefix = [nums[0]];

        for (var i = 1; i < nums.Count; i++)
        {
            prefix.Add(nums[i] + prefix[^1]);
        }

        var result = 0;
        for (var i = 0; i < nums.Count - 1; i++)
        {
            var left = prefix[i];
            var right = prefix[nums.Count - 1] - prefix[i + 1] + nums[i + 1];
            if (left >= right) result++;
        }

        return result;
    }

    public static int[] RunningSum(int[] nums)
    {
        // https://leetcode.com/problems/running-sum-of-1d-array/
        var result = new int[nums.Length];
        result[0] = nums[0];

        for (var i = 1; i < nums.Length; i++)
        {
            result[i] = nums[i] + result[i - 1];
        }

        return result;
    }

    public static int MinStartValue(int[] nums)
    {
        // https://leetcode.com/problems/minimum-value-to-get-positive-step-by-step-sum/
        var prefix = new int[nums.Length];
        prefix[0] = nums[0];

        for (var i = 1; i < nums.Length; i++)
        {
            prefix[i] = nums[i] + prefix[i - 1];
        }

        return Math.Max(1, 1 - prefix.Min());
    }

    public static int[] GetAverages(int[] nums, int k)
    {
        // https://leetcode.com/problems/k-radius-subarray-averages/
        var result = new int[nums.Length];
        var prefix = new long[nums.Length];
        prefix[0] = nums[0];

        for (var i = 1; i < nums.Length; i++)
        {
            prefix[i] = prefix[i - 1] + nums[i];
        }

        for (var i = 0; i < nums.Length; i++)
        {
            var leftIndex = i - k;
            var rightIndex = i + k;
            if (leftIndex < 0 || rightIndex > nums.Length - 1)
            {
                result[i] = -1;
                continue;
            }

            var sum = prefix[rightIndex] - prefix[leftIndex] + nums[leftIndex];
            result[i] = (int)(sum / (2 * k + 1));
        }

        return result;
    }

    public static int LargestAltitude(int[] gain)
    {
        // https://leetcode.com/problems/find-the-highest-altitude/
        // The altitude after each step is a running prefix sum of gain.
        var altitude = 0;
        var highest = 0;

        foreach (var step in gain)
        {
            altitude += step;
            highest = Math.Max(highest, altitude);
        }

        return highest;
    }

    public static int PivotIndex(int[] nums)
    {
        // https://leetcode.com/problems/find-pivot-index/
        List<int> prefix = [nums[0]];

        for (var i = 1; i < nums.Length; i++)
        {
            prefix.Add(prefix[^1] + nums[i]);
        }

        for (var i = 0; i < nums.Length; i++)
        {
            var leftSum = prefix[i] - nums[i];
            var rightSum = prefix[^1] - prefix[i];
            if (leftSum == rightSum) return i;
        }

        return -1;
    }
}
