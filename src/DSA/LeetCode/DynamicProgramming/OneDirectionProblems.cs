namespace DSA.LeetCode.DynamicProgramming;

// 1D DP problems. Each class has a static entry point with the LeetCode signature,
// a top-down (memoized recursion) solution and a bottom-up (tabulation) solution.
// The top-down memo lives on the instance, so use a fresh instance per input.

// https://leetcode.com/problems/house-robber/
public class HouseRobberSolution
{
    private readonly Dictionary<int, int> _memo = [];

    public static int Rob(int[] nums) => RobDPBottomUp(nums);

    // Best loot from houses 0..n.
    public int RobDPTopDown(int n, int[] nums)
    {
        if (n == 0) return nums[0];
        if (n == 1) return Math.Max(nums[0], nums[1]);
        if (_memo.TryGetValue(n, out var cached)) return cached;

        return _memo[n] = Math.Max(RobDPTopDown(n - 2, nums) + nums[n], RobDPTopDown(n - 1, nums));
    }

    public static int RobDPBottomUp(int[] nums)
    {
        if (nums.Length == 1) return nums[0];

        var dp = new int[nums.Length];
        dp[0] = nums[0];
        dp[1] = Math.Max(nums[0], nums[1]);

        for (var i = 2; i < nums.Length; i++)
        {
            dp[i] = Math.Max(dp[i - 2] + nums[i], dp[i - 1]);
        }

        return dp[^1];
    }
}

// https://leetcode.com/problems/longest-increasing-subsequence/
public class LongestIncreasingSubsequenceSolution
{
    private readonly Dictionary<int, int> _memo = [];

    // The LIS can end at any index, so take the best over all of them.
    public int LengthOfLIS(int[] nums)
    {
        var answer = 0;
        for (var i = 0; i < nums.Length; i++)
        {
            answer = Math.Max(answer, LengthOfLISTopDown(i, nums));
        }

        return answer;
    }

    // Length of the longest increasing subsequence that ends at index n.
    public int LengthOfLISTopDown(int n, int[] nums)
    {
        if (_memo.TryGetValue(n, out var cached)) return cached;

        var answer = 1;
        for (var i = 0; i < n; i++)
        {
            if (nums[i] < nums[n]) answer = Math.Max(answer, LengthOfLISTopDown(i, nums) + 1);
        }

        return _memo[n] = answer;
    }

    public static int LengthOfLISBottomUp(int[] nums)
    {
        var dp = new int[nums.Length]; // dp[i] = LIS length ending at index i

        for (var i = 0; i < nums.Length; i++)
        {
            dp[i] = 1;
            for (var j = 0; j < i; j++)
            {
                if (nums[j] < nums[i]) dp[i] = Math.Max(dp[i], dp[j] + 1);
            }
        }

        return dp.Max();
    }
}

// https://leetcode.com/problems/solving-questions-with-brainpower/
public class SolvingQuestionsWithBrainpowerSolution
{
    private readonly Dictionary<int, long> _memo = [];

    public static long MostPoints(int[][] questions) => MostPointsBottomUp(questions);

    // Best score obtainable from question n onward.
    public long MostPointsTopDown(int n, int[][] questions)
    {
        if (n >= questions.Length) return 0;
        if (_memo.TryGetValue(n, out var cached)) return cached;

        var skip = MostPointsTopDown(n + 1, questions);
        var take = questions[n][0] + MostPointsTopDown(n + 1 + questions[n][1], questions);

        return _memo[n] = Math.Max(skip, take);
    }

    public static long MostPointsBottomUp(int[][] questions)
    {
        var n = questions.Length;
        var dp = new long[n + 1]; // dp[i] = best score from question i onward; dp[n] = 0

        for (var i = n - 1; i >= 0; i--)
        {
            var next = Math.Min(i + 1 + questions[i][1], n);
            dp[i] = Math.Max(questions[i][0] + dp[next], dp[i + 1]);
        }

        return dp[0];
    }
}

// https://leetcode.com/problems/climbing-stairs/
public class ClimbStairsSolution
{
    private readonly Dictionary<int, int> _memo = [];

    public static int ClimbStairs(int n) => ClimbStairsBottomUp(n);

    public int ClimbStairsTopDown(int n)
    {
        if (n <= 2) return n;
        if (_memo.TryGetValue(n, out var cached)) return cached;

        return _memo[n] = ClimbStairsTopDown(n - 1) + ClimbStairsTopDown(n - 2);
    }

    public static int ClimbStairsBottomUp(int n)
    {
        if (n <= 2) return n;

        var dp = new int[n + 1];
        dp[1] = 1;
        dp[2] = 2;

        for (var i = 3; i <= n; i++)
        {
            dp[i] = dp[i - 1] + dp[i - 2];
        }

        return dp[n];
    }
}

// https://leetcode.com/problems/coin-change/
public class CoinChangeSolution
{
    private readonly Dictionary<int, int> _memo = [];

    public static int CoinChange(int[] coins, int amount) => CoinChangeBottomUp(coins, amount);

    // Fewest coins that make up amount, or -1 when it cannot be made.
    public int CoinChangeTopDown(int[] coins, int amount)
    {
        if (amount < 0) return -1;
        if (amount == 0) return 0;
        if (_memo.TryGetValue(amount, out var cached)) return cached;

        var minCount = int.MaxValue;
        foreach (var coin in coins)
        {
            var rest = CoinChangeTopDown(coins, amount - coin);
            if (rest != -1) minCount = Math.Min(minCount, rest + 1);
        }

        return _memo[amount] = minCount == int.MaxValue ? -1 : minCount;
    }

    public static int CoinChangeBottomUp(int[] coins, int amount)
    {
        var dp = new int[amount + 1];
        Array.Fill(dp, amount + 1); // amount + 1 acts as infinity: no answer needs more than amount coins
        dp[0] = 0;

        for (var i = 1; i <= amount; i++)
        {
            foreach (var coin in coins)
            {
                if (coin <= i) dp[i] = Math.Min(dp[i], dp[i - coin] + 1);
            }
        }

        return dp[amount] > amount ? -1 : dp[amount];
    }
}
