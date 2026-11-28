namespace DSA.LeetCode.Backtracking;

// Backtracking "generation" problems: build a candidate one choice at a time,
// record it once it is complete, and undo the last choice before trying the next one.
public static class Generation
{
    // https://leetcode.com/problems/permutations/
    public static IList<IList<int>> Permute(int[] nums)
    {
        List<IList<int>> result = [];
        List<int> current = [];
        Backtrack();
        return result;

        void Backtrack()
        {
            if (current.Count == nums.Length)
            {
                result.Add([.. current]);
                return;
            }

            foreach (var num in nums)
            {
                if (current.Contains(num)) continue;

                current.Add(num);
                Backtrack();
                current.RemoveAt(current.Count - 1);
            }
        }
    }

    // https://leetcode.com/problems/subsets/
    public static IList<IList<int>> Subsets(int[] nums)
    {
        List<IList<int>> result = [];
        List<int> current = [];
        Backtrack(0);
        return result;

        void Backtrack(int start)
        {
            result.Add([.. current]);

            for (var i = start; i < nums.Length; i++)
            {
                current.Add(nums[i]);
                Backtrack(i + 1);
                current.RemoveAt(current.Count - 1);
            }
        }
    }

    // https://leetcode.com/problems/combinations/
    public static IList<IList<int>> Combine(int n, int k)
    {
        List<IList<int>> result = [];
        List<int> current = [];
        Backtrack(1);
        return result;

        void Backtrack(int start)
        {
            if (current.Count == k)
            {
                result.Add([.. current]);
                return;
            }

            for (var i = start; i <= n; i++)
            {
                current.Add(i);
                Backtrack(i + 1);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}
