namespace DSA.LeetCode.DynamicProgramming;

// Framework for DP, shown on one problem:
//   1. a function/array that answers the problem for a given state (dp(i) = min cost to reach step i)
//   2. a recurrence that combines smaller states (dp(i) = min(dp(i - 1) + cost[i - 1], dp(i - 2) + cost[i - 2]))
//   3. base cases (dp(0) = dp(1) = 0)
// Top-down = recursion + memo; bottom-up = fill a table starting from the base cases.

// https://leetcode.com/problems/min-cost-climbing-stairs/
public class MinCostClimbingStairsSolution
{
    private readonly Dictionary<int, int> _memo = [];

    public static int MinCostClimbingStairs(int[] cost) => MinCostClimbingStairsDPBottomUp(cost.Length, cost);

    // Top-down: start from n and recurse toward the base cases.
    public int MinCostClimbingStairsDPTopDown(int n, int[] cost)
    {
        if (n <= 1) return 0;
        if (_memo.TryGetValue(n, out var cached)) return cached;

        return _memo[n] = Math.Min(
            MinCostClimbingStairsDPTopDown(n - 1, cost) + cost[n - 1],
            MinCostClimbingStairsDPTopDown(n - 2, cost) + cost[n - 2]);
    }

    // Bottom-up: start from the base cases and build up to n.
    public static int MinCostClimbingStairsDPBottomUp(int n, int[] cost)
    {
        var dp = new int[n + 1]; // dp[0] = dp[1] = 0

        for (var i = 2; i <= n; i++)
        {
            dp[i] = Math.Min(dp[i - 1] + cost[i - 1], dp[i - 2] + cost[i - 2]);
        }

        return dp[n];
    }
}
