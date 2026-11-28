namespace DSA.LeetCode.ArrayAndString;

// Sliding window templates.
//
// Variable-size window:
//   left = 0
//   for right in 0..n-1:
//       add nums[right] to the window
//       while the window is invalid:
//           remove nums[left] from the window; left++
//       update the answer, e.g. with the window length right - left + 1
//
// Counting subarrays: fix the right bound; every left bound in [left, right] gives a valid window,
// so exactly right - left + 1 valid windows end at index right.
//
// Fixed-size window of length k:
//   build the first window from nums[0..k-1]
//   for i in k..n-1: add nums[i], remove nums[i - k], update the answer
public static class SlidingWindow
{
    // Example 1: Given an array of positive integers nums and an integer k,
    // find the length of the longest subarray whose sum is less than or equal to k.
    public static int FindMaxLengthOfTheSubArraySmallerThanK(List<int> nums, int k)
    {
        var left = 0;
        var curr = 0;
        var answer = 0;

        for (var right = 0; right < nums.Count; right++)
        {
            curr += nums[right];

            while (curr > k)
            {
                curr -= nums[left];
                left++;
            }

            answer = Math.Max(answer, right - left + 1);
        }

        return answer;
    }

    // Example 2: Given a binary string s, find the length of the longest substring
    // that contains at most one '0' (i.e. flip at most one '0' to get all '1's).
    public static int FindTheLongestLengthOfSubStringThatContainOnlyOne(string s)
    {
        var answer = 0;
        var left = 0;
        var zeros = 0;

        for (var right = 0; right < s.Length; right++)
        {
            if (s[right] == '0') zeros++;

            while (zeros > 1)
            {
                if (s[left] == '0') zeros--;
                left++;
            }

            answer = Math.Max(answer, right - left + 1);
        }

        return answer;
    }

    // Counting subarrays
    public static int NumSubArrayProductLessThanK(List<int> nums, int k)
    {
        // https://leetcode.com/problems/subarray-product-less-than-k/
        if (k <= 1) return 0;

        var answer = 0;
        var left = 0;
        var curr = 1;

        for (var right = 0; right < nums.Count; right++)
        {
            curr *= nums[right];

            while (curr >= k)
            {
                curr /= nums[left];
                left++;
            }

            answer += right - left + 1;
        }

        return answer;
    }

    // Fixed window size
    // Given an integer array nums and an integer k, find the sum of the subarray with the largest sum whose length is k.
    public static int FindBestSubArray(List<int> nums, int k)
    {
        var curr = 0;

        for (var i = 0; i < k; i++)
        {
            curr += nums[i];
        }

        var result = curr;

        for (var i = k; i < nums.Count; i++)
        {
            curr += nums[i] - nums[i - k];
            result = Math.Max(curr, result);
        }

        return result;
    }

    public static double FindMaxAverage(int[] nums, int k)
    {
        // https://leetcode.com/problems/maximum-average-subarray-i/
        double curr = 0;

        for (var i = 0; i < k; i++)
        {
            curr += nums[i];
        }

        var result = curr;
        for (var i = k; i < nums.Length; i++)
        {
            curr += nums[i] - nums[i - k];
            result = Math.Max(result, curr);
        }

        return result / k;
    }

    public static int LongestOnes(int[] nums, int k)
    {
        // https://leetcode.com/problems/max-consecutive-ones-iii/
        var result = 0;
        var zeros = 0;
        var left = 0;

        for (var right = 0; right < nums.Length; right++)
        {
            if (nums[right] == 0) zeros++;

            while (zeros > k)
            {
                if (nums[left] == 0) zeros--;
                left++;
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;
    }

    // Exercises
    public static int MinSubArrayLen(int target, int[] nums)
    {
        // https://leetcode.com/problems/minimum-size-subarray-sum/
        var curr = 0;
        var left = 0;
        var answer = int.MaxValue;

        for (var right = 0; right < nums.Length; right++)
        {
            curr += nums[right];
            while (curr >= target)
            {
                answer = Math.Min(answer, right - left + 1);
                curr -= nums[left];
                left++;
            }
        }

        return answer == int.MaxValue ? 0 : answer;
    }

    public static int MaxVowels(string s, int k)
    {
        // https://leetcode.com/problems/maximum-number-of-vowels-in-a-substring-of-given-length/
        var curr = 0;

        for (var i = 0; i < k; i++)
        {
            if (IsVowel(s[i])) curr++;
        }

        var answer = curr;
        for (var right = k; right < s.Length; right++)
        {
            if (curr == k) return k;
            if (IsVowel(s[right - k])) curr--;
            if (IsVowel(s[right])) curr++;
            answer = Math.Max(answer, curr);
        }

        return answer;
    }

    private static bool IsVowel(char ch) => "aeiou".Contains(char.ToLowerInvariant(ch));

    public static int EqualSubstring(string s, string t, int maxCost)
    {
        // https://leetcode.com/problems/get-equal-substrings-within-budget/
        var answer = 0;
        var cost = 0;
        var left = 0;

        for (var right = 0; right < s.Length; right++)
        {
            cost += Math.Abs(s[right] - t[right]);

            while (cost > maxCost)
            {
                cost -= Math.Abs(s[left] - t[left]);
                left++;
            }

            answer = Math.Max(answer, right - left + 1);
        }

        return answer;
    }
}
