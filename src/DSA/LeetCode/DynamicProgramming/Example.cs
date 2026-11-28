using DSA.Algorithm.DynamicProgramming;
using static DSA.Utils;

namespace DSA.LeetCode.DynamicProgramming;

public static class DynamicProgrammingExample
{
    public static void Run()
    {
        Header("Warm-up: Fibonacci");
        Print(Fibonacci.Memoized(10));
        Print(Fibonacci.Tabulated(10));

        Header("Framework for DP");
        Print(MinCostClimbingStairsSolution.MinCostClimbingStairs([10, 15, 20]));
        Print(MinCostClimbingStairsSolution.MinCostClimbingStairs([1, 100, 1, 1, 1, 100, 1, 1, 100, 1]));

        Header("1D problems");
        Print(HouseRobberSolution.Rob([1, 2, 3, 1]));
        Print(HouseRobberSolution.Rob([2, 7, 9, 3, 1]));
        Print(new LongestIncreasingSubsequenceSolution().LengthOfLIS([10, 9, 2, 5, 3, 7, 101, 18]));
        Print(new LongestIncreasingSubsequenceSolution().LengthOfLIS([0, 1, 0, 3, 2, 3]));
        Print(new LongestIncreasingSubsequenceSolution().LengthOfLIS([7, 7, 7, 7, 7, 7, 7]));
        Print(SolvingQuestionsWithBrainpowerSolution.MostPoints([[3, 2], [4, 3], [4, 4], [2, 5]]));
        Print(SolvingQuestionsWithBrainpowerSolution.MostPoints([[1, 1], [2, 2], [3, 3], [4, 4], [5, 5]]));
        Print(ClimbStairsSolution.ClimbStairs(2));
        Print(ClimbStairsSolution.ClimbStairs(3));
        Print(ClimbStairsSolution.ClimbStairs(4));
        Print(CoinChangeSolution.CoinChange([1, 2, 5], 11));
        Print(CoinChangeSolution.CoinChange([2], 3));
        Print(CoinChangeSolution.CoinChange([1], 0));
    }
}
