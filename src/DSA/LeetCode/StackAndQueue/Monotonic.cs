namespace DSA.LeetCode.StackAndQueue;

// Monotonic stack/deque: keep the stored items sorted by popping everything that breaks the order
// before pushing a new item. Each item is pushed and popped at most once, so the whole pass is O(n).
public static class Monotonic
{
    // https://leetcode.com/problems/daily-temperatures/
    public static int[] DailyTemperatures(int[] temperatures)
    {
        var result = new int[temperatures.Length];
        Stack<int> stack = new(); // indices of days still waiting for a warmer day (temperatures decreasing)

        for (var i = 0; i < temperatures.Length; i++)
        {
            while (stack.Count != 0 && temperatures[stack.Peek()] < temperatures[i])
            {
                var j = stack.Pop();
                result[j] = i - j;
            }

            stack.Push(i);
        }

        return result;
    }

    // https://leetcode.com/problems/sliding-window-maximum/
    public static int[] MaxSlidingWindow(int[] nums, int k)
    {
        List<int> deque = []; // indices whose values are decreasing; deque[0] is the window maximum
        List<int> result = [];

        for (var i = 0; i < nums.Length; i++)
        {
            // Smaller values in front of nums[i] can never be the maximum again.
            while (deque.Count != 0 && nums[deque[^1]] < nums[i])
            {
                deque.RemoveAt(deque.Count - 1);
            }

            deque.Add(i);

            // The maximum slid out of the window on the left.
            if (deque[0] + k == i)
            {
                deque.RemoveAt(0);
            }

            // Only record once the first full window has been seen.
            if (i >= k - 1)
            {
                result.Add(nums[deque[0]]);
            }
        }

        return [.. result];
    }

    // https://leetcode.com/problems/longest-continuous-subarray-with-absolute-diff-less-than-or-equal-to-limit/
    public static int LongestSubarray(int[] nums, int limit)
    {
        // Two monotonic deques of values: maxDeque is decreasing (front = window max),
        // minDeque is increasing (front = window min).
        // ponytail: List.RemoveAt(0) is O(n), so the worst case is O(n^2); use LinkedList<int> (O(1) at both ends) for large inputs.
        List<int> maxDeque = [];
        List<int> minDeque = [];
        var left = 0;
        var answer = 0;

        for (var right = 0; right < nums.Length; right++)
        {
            while (maxDeque.Count != 0 && maxDeque[^1] < nums[right]) maxDeque.RemoveAt(maxDeque.Count - 1);
            while (minDeque.Count != 0 && minDeque[^1] > nums[right]) minDeque.RemoveAt(minDeque.Count - 1);
            maxDeque.Add(nums[right]);
            minDeque.Add(nums[right]);

            // Shrink from the left until max - min fits within the limit again.
            while (maxDeque[0] - minDeque[0] > limit)
            {
                if (maxDeque[0] == nums[left]) maxDeque.RemoveAt(0);
                if (minDeque[0] == nums[left]) minDeque.RemoveAt(0);
                left++;
            }

            answer = Math.Max(answer, right - left + 1);
        }

        return answer;
    }
}
