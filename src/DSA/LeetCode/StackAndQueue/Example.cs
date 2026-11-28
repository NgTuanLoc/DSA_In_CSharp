using static DSA.Utils;

namespace DSA.LeetCode.StackAndQueue;

public static class StackAndQueueExample
{
    public static void Run()
    {
        Header("Stacks");
        Print(Stacks.IsValid("()[]{}"));
        Print(Stacks.IsValid("(]"));
        Print(Stacks.IsValid("([)]"));
        Print(Stacks.RemoveDuplicates("abbaca"));
        Print(Stacks.RemoveDuplicates("azxxzy"));
        Print(Stacks.BackspaceCompare("ab#c", "ad#c"));
        Print(Stacks.BackspaceCompare("a#c", "b"));
        Print(Stacks.SimplifyPath("/home//foo/"));
        Print(Stacks.SimplifyPath("/home/user/Documents/../Pictures"));
        Print(Stacks.SimplifyPath("/../"));
        Print(Stacks.SimplifyPath("/.../a/../b/c/../d/./"));
        Print(Stacks.MakeGood("leEeetcode"));
        Print(Stacks.MakeGood("abBAcC"));

        Header("Queues");
        var counter = new RecentCounter();
        Print(counter.Ping(1));
        Print(counter.Ping(100));
        Print(counter.Ping(3001));
        Print(counter.Ping(3002));

        var average = new MovingAverage(3);
        Print(average.Next(1));
        Print(average.Next(10));
        Print(average.Next(3));
        Print(average.Next(5));

        Header("Monotonic stacks and deques");
        Print(Monotonic.DailyTemperatures([73, 74, 75, 71, 69, 72, 76, 73]));
        Print(Monotonic.DailyTemperatures([30, 60, 90]));
        Print(Monotonic.MaxSlidingWindow([1, 3, -1, -3, 5, 3, 6, 7], 3));
        Print(Monotonic.LongestSubarray([8, 2, 4, 7], 4));
        Print(Monotonic.LongestSubarray([10, 1, 2, 4, 7, 2], 5));
        Print(Monotonic.LongestSubarray([4, 2, 2, 2, 4, 4, 2, 2], 0));
    }
}
