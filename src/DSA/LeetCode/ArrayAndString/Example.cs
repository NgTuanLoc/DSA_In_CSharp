using static DSA.Utils;

namespace DSA.LeetCode.ArrayAndString;

public static class ArrayAndStringExample
{
    public static void Run()
    {
        Header("Two Pointers");
        Print(TwoPointers.CheckPalindrome("racecar"));
        Print(TwoPointers.CheckForTarget([1, 2, 4, 6, 8, 9, 14, 15], 13));
        Print(TwoPointers.CombineTwoSortedList([1, 4, 7, 20], [3, 5, 6]));
        Print(TwoPointers.IsSubSequence("ace", "abcde"));
        Print(TwoPointers.SortedSquares([-7, -3, 2, 3, 11]));

        char[] letters = [.. "abcde"];
        TwoPointers.ReverseString(letters);
        Print(letters);

        Header("Two Pointers - exercises");
        Print(TwoPointers.ReverseWords("Let's take LeetCode contest"));
        Print(TwoPointers.ReverseOnlyLetters("a-bC-dEf-ghIj"));
        Print(TwoPointers.GetCommon([1, 2, 3, 6], [2, 3, 4, 5]));
        Print(TwoPointers.ReversePrefix("abcdefd", 'd'));

        int[] zeroes = [0, 1, 0, 3, 12];
        TwoPointers.MoveZeroes(zeroes);
        Print(zeroes);

        Header("Sliding Window");
        Print(SlidingWindow.FindMaxLengthOfTheSubArraySmallerThanK([3, 1, 2, 7, 4, 2, 1, 1, 5], 8));
        Print(SlidingWindow.FindTheLongestLengthOfSubStringThatContainOnlyOne("1101100111"));
        Print(SlidingWindow.NumSubArrayProductLessThanK([10, 5, 2, 6], 100));
        Print(SlidingWindow.FindBestSubArray([3, -1, 4, 12, -8, 5, 6], 4));
        Print(SlidingWindow.FindMaxAverage([1, 12, -5, -6, 50, 3], 4));
        Print(SlidingWindow.LongestOnes([1, 1, 1, 0, 0, 0, 1, 1, 1, 1, 0], 2));
        Print(SlidingWindow.LongestOnes([0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 1, 1, 0, 0, 0, 1, 1, 1, 1], 3));

        Header("Sliding Window - exercises");
        Print(SlidingWindow.MinSubArrayLen(7, [2, 3, 1, 2, 4, 3]));
        Print(SlidingWindow.MinSubArrayLen(4, [1, 4, 4]));
        Print(SlidingWindow.MinSubArrayLen(11, [1, 1, 1, 1, 1, 1, 1, 1]));
        Print(SlidingWindow.MaxVowels("abciiidef", 3));
        Print(SlidingWindow.MaxVowels("leetcode", 3));
        Print(SlidingWindow.EqualSubstring("abcd", "bcdf", 3));
        Print(SlidingWindow.EqualSubstring("abcd", "cdef", 3));
        Print(SlidingWindow.EqualSubstring("abcd", "acde", 0));

        Header("Prefix Sum");
        Print(PrefixSum.AnswerQueries([1, 6, 3, 2, 7, 2], [[0, 3], [2, 5], [2, 4]], 13));
        Print(PrefixSum.WaysToSplitArray([10, 4, -8, 7]));
        Print(PrefixSum.RunningSum([1, 2, 3, 4]));
        Print(PrefixSum.MinStartValue([-3, 2, -3, 4, 2]));
        Print(PrefixSum.MinStartValue([1, -2, -3]));
        Print(PrefixSum.GetAverages([7, 4, 3, 9, 1, 8, 5, 2, 6], 3));

        Header("Prefix Sum - exercises");
        Print(PrefixSum.LargestAltitude([-5, 1, 5, 0, -7]));
        Print(PrefixSum.LargestAltitude([-4, -3, -2, -1, 4, 3, 2]));
        Print(PrefixSum.PivotIndex([1, 7, 3, 6, 5, 6]));
        Print(PrefixSum.PivotIndex([1, 2, 3]));
        Print(PrefixSum.PivotIndex([2, 1, -1]));
    }
}
