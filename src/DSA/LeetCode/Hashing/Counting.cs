namespace DSA.LeetCode.Hashing;

// Counting: a hash map from item to frequency, built with counts[x] = counts.GetValueOrDefault(x) + 1.
public static class Counting
{
    // Example 1: Find the length of the longest substring of s that contains at most k distinct characters.
    // e.g. s = "eceba", k = 2 -> 3 ("ece").
    public static int FindLongestSubstring(string s, int k)
    {
        Dictionary<char, int> counts = [];
        var answer = 0;
        var left = 0;

        for (var right = 0; right < s.Length; right++)
        {
            counts[s[right]] = counts.GetValueOrDefault(s[right]) + 1;

            while (counts.Count > k)
            {
                counts[s[left]]--;
                if (counts[s[left]] == 0) counts.Remove(s[left]);
                left++;
            }

            answer = Math.Max(answer, right - left + 1);
        }

        return answer;
    }

    public static IList<int> Intersection(int[][] nums)
    {
        // https://leetcode.com/problems/intersection-of-multiple-arrays/
        // Each array holds distinct values, so a value is in every array exactly when its count equals nums.Length.
        Dictionary<int, int> counts = [];

        foreach (var array in nums)
        {
            foreach (var num in array)
            {
                counts[num] = counts.GetValueOrDefault(num) + 1;
            }
        }

        return [.. counts.Where(entry => entry.Value == nums.Length).Select(entry => entry.Key).Order()];
    }

    public static bool AreOccurrencesEqual(string s)
    {
        // https://leetcode.com/problems/check-if-all-characters-have-equal-number-of-occurrences/
        Dictionary<char, int> counts = [];

        foreach (var c in s)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }

        return counts.Values.Distinct().Count() == 1;
    }

    public static int SubArraySum(int[] nums, int k)
    {
        // https://leetcode.com/problems/subarray-sum-equals-k/
        // prefixCounts[p] = how many prefixes summed to p; a subarray ending here sums to k when curr - k was a prefix.
        Dictionary<int, int> prefixCounts = new() { [0] = 1 };
        var answer = 0;
        var curr = 0;

        foreach (var num in nums)
        {
            curr += num;
            answer += prefixCounts.GetValueOrDefault(curr - k);
            prefixCounts[curr] = prefixCounts.GetValueOrDefault(curr) + 1;
        }

        return answer;
    }

    public static int NumberOfSubArrays(int[] nums, int k)
    {
        // https://leetcode.com/problems/count-number-of-nice-subarrays/
        // Same as SubArraySum, where the prefix counts odd numbers instead of summing values.
        Dictionary<int, int> prefixCounts = new() { [0] = 1 };
        var answer = 0;
        var curr = 0;

        foreach (var num in nums)
        {
            curr += num % 2;
            answer += prefixCounts.GetValueOrDefault(curr - k);
            prefixCounts[curr] = prefixCounts.GetValueOrDefault(curr) + 1;
        }

        return answer;
    }

    public static IList<IList<int>> FindWinners(int[][] matches)
    {
        // https://leetcode.com/problems/find-players-with-zero-or-one-losses/
        Dictionary<int, int> losses = [];

        foreach (var match in matches)
        {
            losses.TryAdd(match[0], 0);
            losses[match[1]] = losses.GetValueOrDefault(match[1]) + 1;
        }

        var players = losses.Keys.Order().ToList();
        return [[.. players.Where(player => losses[player] == 0)], [.. players.Where(player => losses[player] == 1)]];
    }

    public static int LargestUniqueNumber(int[] nums)
    {
        // https://leetcode.com/problems/largest-unique-number/
        Dictionary<int, int> counts = [];

        foreach (var num in nums)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        return counts.Where(entry => entry.Value == 1).Select(entry => entry.Key).DefaultIfEmpty(-1).Max();
    }

    public static int MaxNumberOfBalloons(string text)
    {
        // https://leetcode.com/problems/maximum-number-of-balloons/
        Dictionary<char, int> counts = [];

        foreach (var c in text)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }

        // Spell "balloon" with the remaining letters until one runs out.
        var result = 0;
        while (true)
        {
            foreach (var c in "balloon")
            {
                if (counts.GetValueOrDefault(c) == 0) return result;
                counts[c]--;
            }

            result++;
        }
    }

    public static int FindMaxLength(int[] nums)
    {
        // https://leetcode.com/problems/contiguous-array/
        // Treat 0 as -1: a subarray is balanced when the running count returns to a value seen before.
        Dictionary<int, int> firstIndex = new() { [0] = -1 };
        var result = 0;
        var count = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            count += nums[i] == 0 ? -1 : 1;

            if (firstIndex.TryGetValue(count, out var index)) result = Math.Max(result, i - index);
            else firstIndex[count] = i;
        }

        return result;
    }
}
