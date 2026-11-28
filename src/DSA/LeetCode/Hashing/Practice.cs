using System.Text;

namespace DSA.LeetCode.Hashing;

public static class Practice
{
    public static IList<IList<string>> GroupAnagrams(string[] strs)
    {
        // https://leetcode.com/problems/group-anagrams/
        // Anagrams share the same letters, so their sorted letters make a common key.
        Dictionary<string, List<string>> groups = [];

        foreach (var word in strs)
        {
            var key = SortString(word);
            if (!groups.TryGetValue(key, out var group))
            {
                group = [];
                groups[key] = group;
            }

            group.Add(word);
        }

        return [.. groups.Values];
    }

    private static string SortString(string str)
    {
        var chars = str.ToCharArray();
        Array.Sort(chars);
        return new string(chars);
    }

    public static int MinimumCardPickup(int[] cards)
    {
        // https://leetcode.com/problems/minimum-consecutive-cards-to-pick-up/
        Dictionary<int, int> lastIndex = [];
        var result = int.MaxValue;

        for (var i = 0; i < cards.Length; i++)
        {
            if (lastIndex.TryGetValue(cards[i], out var previous))
            {
                result = Math.Min(result, i - previous + 1);
            }

            lastIndex[cards[i]] = i;
        }

        return result == int.MaxValue ? -1 : result;
    }

    public static int EqualPairs(int[][] grid)
    {
        // https://leetcode.com/problems/equal-row-and-column-pairs/
        // Count each row's values as a string key, then look every column up among them.
        Dictionary<string, int> rowCounts = [];

        foreach (var row in grid)
        {
            var key = string.Join(',', row);
            rowCounts[key] = rowCounts.GetValueOrDefault(key) + 1;
        }

        var result = 0;
        for (var col = 0; col < grid.Length; col++)
        {
            result += rowCounts.GetValueOrDefault(string.Join(',', grid.Select(row => row[col])));
        }

        return result;
    }

    public static bool CanConstruct(string ransomNote, string magazine)
    {
        // https://leetcode.com/problems/ransom-note/
        Dictionary<char, int> counts = [];

        foreach (var c in magazine)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }

        foreach (var c in ransomNote)
        {
            if (counts.GetValueOrDefault(c) == 0) return false;
            counts[c]--;
        }

        return true;
    }

    public static int NumJewelsInStones(string jewels, string stones)
    {
        // https://leetcode.com/problems/jewels-and-stones/
        HashSet<char> jewelSet = [.. jewels];
        return stones.Count(jewelSet.Contains);
    }

    public static int LengthOfLongestSubstring(string s)
    {
        // https://leetcode.com/problems/longest-substring-without-repeating-characters/
        if (s.Length <= 1) return s.Length;

        var result = 0;
        Dictionary<char, int> lastIndex = new() { [s[0]] = 0 };

        for (var j = 1; j < s.Length; j++)
        {
            if (!lastIndex.TryGetValue(s[j], out var removeIndex))
            {
                lastIndex[s[j]] = j;
                continue;
            }

            // s[j] repeats: drop every character at or before its previous occurrence.
            result = Math.Max(result, lastIndex.Count);
            while (removeIndex >= 0)
            {
                if (lastIndex.TryGetValue(s[removeIndex], out var index) && index == removeIndex)
                {
                    lastIndex.Remove(s[removeIndex]);
                }

                removeIndex--;
            }

            lastIndex[s[j]] = j;
        }

        return Math.Max(result, lastIndex.Count);
    }

    // Exercises
    public static bool ContainsDuplicate(int[] nums)
    {
        // https://leetcode.com/problems/contains-duplicate/
        HashSet<int> seen = [];

        foreach (var num in nums)
        {
            if (!seen.Add(num)) return true;
        }

        return false;
    }

    public static string DestCity(IList<IList<string>> paths)
    {
        // https://leetcode.com/problems/destination-city/
        // The destination is the only city that never appears as a starting point.
        HashSet<string> origins = [.. paths.Select(path => path[0])];
        return paths.Select(path => path[1]).FirstOrDefault(city => !origins.Contains(city)) ?? "";
    }

    public static bool IsPathCrossing(string path)
    {
        // https://leetcode.com/problems/path-crossing/
        var position = (X: 0, Y: 0);
        HashSet<(int X, int Y)> visited = [position];

        foreach (var direction in path)
        {
            position = direction switch
            {
                'N' => (position.X, position.Y + 1),
                'S' => (position.X, position.Y - 1),
                'E' => (position.X + 1, position.Y),
                _ => (position.X - 1, position.Y), // 'W'
            };

            if (!visited.Add(position)) return true;
        }

        return false;
    }

    // Counting
    public static int SumOfUnique(int[] nums)
    {
        // https://leetcode.com/problems/sum-of-unique-elements/
        Dictionary<int, int> counts = [];

        foreach (var num in nums)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        return counts.Where(entry => entry.Value == 1).Sum(entry => entry.Key);
    }

    public static int MaxFrequencyElements(int[] nums)
    {
        // https://leetcode.com/problems/count-elements-with-maximum-frequency/
        Dictionary<int, int> counts = [];

        foreach (var num in nums)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        var max = counts.Values.DefaultIfEmpty(0).Max();
        return counts.Values.Where(count => count == max).Sum();
    }

    public static int FindLucky(int[] arr)
    {
        // https://leetcode.com/problems/find-lucky-integer-in-an-array/
        Dictionary<int, int> counts = [];

        foreach (var num in arr)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        return counts.Where(entry => entry.Key == entry.Value).Select(entry => entry.Key).DefaultIfEmpty(-1).Max();
    }

    public static bool UniqueOccurrences(int[] arr)
    {
        // https://leetcode.com/problems/unique-number-of-occurrences/
        Dictionary<int, int> counts = [];

        foreach (var num in arr)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        return counts.Values.Distinct().Count() == counts.Count;
    }

    public static string FrequencySort(string s)
    {
        // https://leetcode.com/problems/sort-characters-by-frequency/
        Dictionary<char, int> counts = [];

        foreach (var c in s)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }

        StringBuilder result = new(s.Length);
        foreach (var (c, count) in counts.OrderByDescending(entry => entry.Value))
        {
            result.Append(c, count);
        }

        return result.ToString();
    }

    public static int MaxSubArrayLength(int[] nums, int k)
    {
        // https://leetcode.com/problems/length-of-longest-subarray-with-at-most-k-frequency/
        var curr = 1;
        var max = 1;
        var left = 0;
        Dictionary<int, int> counts = new() { [nums[0]] = 1 };

        for (var right = 1; right < nums.Length; right++)
        {
            curr++;
            counts[nums[right]] = counts.GetValueOrDefault(nums[right]) + 1;

            while (counts[nums[right]] > k)
            {
                counts[nums[left]]--;
                left++;
                curr--;
            }

            max = Math.Max(max, curr);
        }

        return max;
    }

    public static int NumIdenticalPairs(int[] nums)
    {
        // https://leetcode.com/problems/number-of-good-pairs/
        // Each new occurrence pairs with every earlier equal value.
        Dictionary<int, int> counts = [];
        var result = 0;

        foreach (var num in nums)
        {
            var seenBefore = counts.GetValueOrDefault(num);
            result += seenBefore;
            counts[num] = seenBefore + 1;
        }

        return result;
    }

    public static int NumSubArraysWithSum(int[] nums, int goal)
    {
        // https://leetcode.com/problems/binary-subarrays-with-sum/
        Dictionary<int, int> prefixCounts = new() { [0] = 1 };
        var result = 0;
        var curr = 0;

        foreach (var num in nums)
        {
            curr += num;
            result += prefixCounts.GetValueOrDefault(curr - goal);
            prefixCounts[curr] = prefixCounts.GetValueOrDefault(curr) + 1;
        }

        return result;
    }

    public static int MaximumUniqueSubArray(int[] nums)
    {
        // https://leetcode.com/problems/maximum-erasure-value/
        HashSet<int> window = [nums[0]];
        var left = 0;
        var curr = nums[0];
        var max = curr;

        for (var right = 1; right < nums.Length; right++)
        {
            if (!window.Add(nums[right]))
            {
                // Shrink past the earlier copy of nums[right]; it stays in the window as the new copy.
                while (nums[left] != nums[right])
                {
                    curr -= nums[left];
                    window.Remove(nums[left]);
                    left++;
                }

                curr -= nums[left];
                left++;
            }

            curr += nums[right];
            max = Math.Max(max, curr);
        }

        return max;
    }

    public static bool CheckInclusion(string s1, string s2)
    {
        // https://leetcode.com/problems/permutation-in-string/
        // Slide a window of s1.Length over s2 and compare its letter counts with s1's.
        var target = CountLetters(s1);
        StringBuilder window = new();

        foreach (var c in s2)
        {
            window.Append(c);
            if (window.Length != s1.Length) continue;
            if (HasSameCounts(target, CountLetters(window.ToString()))) return true;
            window.Remove(0, 1);
        }

        return false;
    }

    private static Dictionary<char, int> CountLetters(string s)
    {
        Dictionary<char, int> counts = [];

        foreach (var c in s)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }

        return counts;
    }

    private static bool HasSameCounts(Dictionary<char, int> expected, Dictionary<char, int> actual) =>
        expected.All(entry => actual.GetValueOrDefault(entry.Key) == entry.Value);

    // General
    public static bool IsIsomorphic(string s, string t)
    {
        // https://leetcode.com/problems/isomorphic-strings/
        Dictionary<char, char> mapping = [];
        HashSet<char> used = [];
        StringBuilder mapped = new();

        for (var i = 0; i < s.Length; i++)
        {
            if (!mapping.TryGetValue(s[i], out var value))
            {
                if (!used.Add(t[i])) return false;
                value = t[i];
                mapping[s[i]] = value;
            }

            mapped.Append(value);
        }

        return mapped.ToString() == t;
    }

    public static bool WordPattern(string pattern, string s)
    {
        // https://leetcode.com/problems/word-pattern/
        var words = s.Split(' ');
        if (pattern.Length != words.Length) return false;

        Dictionary<char, string> mapping = [];
        HashSet<string> used = [];

        for (var i = 0; i < words.Length; i++)
        {
            if (!mapping.TryGetValue(pattern[i], out var word))
            {
                if (!used.Add(words[i])) return false;
                word = words[i];
                mapping[pattern[i]] = word;
            }

            if (word != words[i]) return false;
        }

        return true;
    }

    public static string CustomSortString(string order, string s)
    {
        // https://leetcode.com/problems/custom-sort-string/
        HashSet<char> ordered = [.. order];
        Dictionary<char, int> counts = []; // occurrences of the ordered characters in s
        StringBuilder others = new();      // characters not mentioned in order keep their relative order

        foreach (var c in s)
        {
            if (ordered.Contains(c)) counts[c] = counts.GetValueOrDefault(c) + 1;
            else others.Append(c);
        }

        StringBuilder result = new(s.Length);
        foreach (var c in order)
        {
            result.Append(c, counts.GetValueOrDefault(c));
        }

        return result.Append(others).ToString();
    }

    public static bool CloseStrings(string word1, string word2)
    {
        // https://leetcode.com/problems/determine-if-two-strings-are-close/
        // Close <=> both words use the same set of letters with the same multiset of letter counts.
        if (word1.Length != word2.Length) return false;

        Dictionary<char, int> counts1 = [];
        Dictionary<char, int> counts2 = [];

        for (var i = 0; i < word1.Length; i++)
        {
            counts1[word1[i]] = counts1.GetValueOrDefault(word1[i]) + 1;
            counts2[word2[i]] = counts2.GetValueOrDefault(word2[i]) + 1;
        }

        List<int> unmatchedCounts = [.. counts2.Values];
        foreach (var (letter, count) in counts1)
        {
            if (!counts2.ContainsKey(letter) || !unmatchedCounts.Remove(count)) return false;
        }

        return true;
    }

    // Same idea as CloseStrings with fixed-size count arrays (lowercase letters only), compared after sorting.
    public static bool CloseStringsWithCountArrays(string word1, string word2)
    {
        if (word1.Length != word2.Length) return false;

        var count1 = new int[26];
        var count2 = new int[26];

        foreach (var c in word1) count1[c - 'a']++;
        foreach (var c in word2) count2[c - 'a']++;

        HashSet<char> letters1 = [.. word1];
        if (!letters1.SetEquals(word2)) return false;

        Array.Sort(count1);
        Array.Sort(count2);
        return count1.SequenceEqual(count2);
    }
}
