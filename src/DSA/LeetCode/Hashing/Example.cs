using static DSA.Utils;

namespace DSA.LeetCode.Hashing;

public static class HashingExample
{
    public static void Run()
    {
        Header("Checking for existence");
        Print(CheckForExistence.TwoSum([5, 2, 7, 10, 3, 9], 8));
        Print(CheckForExistence.RepeatedCharacter("abcdeda"));
        Print(CheckForExistence.FindNumbers([5, 2, 7, 10, 3, 9]));
        Print(CheckForExistence.CheckIfPangram("thequickbrownfoxjumpsoverthelazydog"));
        Print(CheckForExistence.CheckIfPangram("leetcode"));
        Print(CheckForExistence.MissingNumber([3, 0, 1]));
        Print(CheckForExistence.MissingNumber([9, 6, 4, 2, 3, 5, 7, 0, 1]));
        Print(CheckForExistence.CountElements([1, 2, 3]));
        Print(CheckForExistence.CountElements([1, 1, 3, 3, 5, 5, 7, 7]));

        Header("Counting");
        Print(Counting.FindLongestSubstring("eceba", 2));
        Print(Counting.Intersection([[3, 1, 2, 4, 5], [1, 2, 3, 4], [3, 4, 5, 6]]));
        Print(Counting.AreOccurrencesEqual("abacbc"));
        Print(Counting.AreOccurrencesEqual("aaabb"));
        Print(Counting.SubArraySum([1, 1, 1], 2));
        Print(Counting.SubArraySum([1, 2, 3], 3));
        Print(Counting.SubArraySum([-1, -1, 1], 0));
        Print(Counting.NumberOfSubArrays([1, 1, 2, 1, 1], 3));
        Print(Counting.NumberOfSubArrays([2, 2, 2, 1, 2, 2, 1, 2, 2, 2], 2));
        Print(Counting.FindWinners([[1, 3], [2, 3], [3, 6], [5, 6], [5, 7], [4, 5], [4, 8], [4, 9], [10, 4], [10, 9]]));
        Print(Counting.LargestUniqueNumber([5, 7, 3, 9, 4, 9, 8, 3, 1]));
        Print(Counting.LargestUniqueNumber([9, 9, 8, 8]));
        Print(Counting.MaxNumberOfBalloons("nlaebolko"));
        Print(Counting.MaxNumberOfBalloons("loonbalxballpoon"));
        Print(Counting.MaxNumberOfBalloons("leetcode"));
        Print(Counting.FindMaxLength([0, 1, 0]));
        Print(Counting.FindMaxLength([0, 1, 0, 0, 1, 1, 0]));

        Header("More hashing");
        Print(Practice.GroupAnagrams(["eat", "tea", "tan", "ate", "nat", "bat"]));
        Print(Practice.MinimumCardPickup([3, 4, 2, 3, 4, 7]));
        Print(Practice.EqualPairs([[3, 2, 1], [1, 7, 6], [2, 7, 7]]));
        Print(Practice.EqualPairs([[3, 1, 2, 2], [1, 4, 4, 5], [2, 4, 2, 2], [2, 4, 2, 2]]));
        Print(Practice.CanConstruct("aa", "ab"));
        Print(Practice.CanConstruct("aa", "aab"));
        Print(Practice.NumJewelsInStones("aA", "aAAbbbb"));
        Print(Practice.LengthOfLongestSubstring("abcabcbb"));
        Print(Practice.LengthOfLongestSubstring("pwwkew"));
        Print(Practice.LengthOfLongestSubstring("dvdf"));

        Header("Hashing - exercises");
        Print(Practice.ContainsDuplicate([1, 2, 3, 1]));
        Print(Practice.ContainsDuplicate([1, 2, 3, 4]));
        Print(Practice.DestCity([["London", "New York"], ["New York", "Lima"], ["Lima", "Sao Paulo"]]));
        Print(Practice.IsPathCrossing("NES"));
        Print(Practice.IsPathCrossing("NESWW"));
        Print(Practice.SumOfUnique([1, 2, 3, 2]));
        Print(Practice.MaxFrequencyElements([1, 2, 2, 3, 1, 4]));
        Print(Practice.FindLucky([1, 2, 2, 3, 3, 3]));
        Print(Practice.FindLucky([2, 2, 2, 3, 3]));
        Print(Practice.UniqueOccurrences([1, 2, 2, 1, 1, 3]));
        Print(Practice.UniqueOccurrences([1, 2]));
        Print(Practice.FrequencySort("tree"));
        Print(Practice.FrequencySort("Aabb"));
        Print(Practice.MaxSubArrayLength([1, 2, 3, 1, 2, 3, 1, 2], 2));
        Print(Practice.NumIdenticalPairs([1, 2, 3, 1, 1, 3]));
        Print(Practice.NumSubArraysWithSum([1, 0, 1, 0, 1], 2));
        Print(Practice.MaximumUniqueSubArray([4, 2, 4, 5, 6]));
        Print(Practice.MaximumUniqueSubArray([5, 2, 1, 2, 5, 2, 1, 2, 5]));
        Print(Practice.CheckInclusion("ab", "eidbaooo"));
        Print(Practice.CheckInclusion("ab", "eidboaoo"));
        Print(Practice.IsIsomorphic("egg", "add"));
        Print(Practice.IsIsomorphic("badc", "baba"));
        Print(Practice.WordPattern("abba", "dog cat cat dog"));
        Print(Practice.WordPattern("abba", "dog cat cat fish"));
        Print(Practice.CustomSortString("cba", "abcd"));
        Print(Practice.CustomSortString("bcafg", "abcd"));
        Print(Practice.CloseStrings("abc", "bca"));
        Print(Practice.CloseStrings("a", "aa"));
        Print(Practice.CloseStrings("cabbba", "abbccc"));
        Print(Practice.CloseStringsWithCountArrays("aua", "bbz"));
    }
}
