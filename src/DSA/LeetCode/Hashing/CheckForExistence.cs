namespace DSA.LeetCode.Hashing;

// Checking for existence: a hash set/map answers "have I seen x?" in O(1).
public static class CheckForExistence
{
    // Two Sum: indices of the two numbers that add up to target, or [-1, -1].
    public static List<int> TwoSum(List<int> nums, int target)
    {
        Dictionary<int, int> needed = []; // value still needed -> index of the number that needs it

        for (var i = 0; i < nums.Count; i++)
        {
            if (needed.TryGetValue(nums[i], out var j)) return [i, j];
            needed.TryAdd(target - nums[i], i);
        }

        return [-1, -1];
    }

    public static char RepeatedCharacter(string s)
    {
        // https://leetcode.com/problems/first-letter-to-appear-twice/
        HashSet<char> seen = [];

        foreach (var c in s)
        {
            if (!seen.Add(c)) return c;
        }

        return 'a';
    }

    // Numbers x for which neither x - 1 nor x + 1 is in the input.
    public static List<int> FindNumbers(List<int> nums)
    {
        HashSet<int> set = [.. nums];
        return [.. nums.Where(num => !set.Contains(num - 1) && !set.Contains(num + 1))];
    }

    public static bool CheckIfPangram(string sentence)
    {
        // https://leetcode.com/problems/check-if-the-sentence-is-pangram/
        var seen = new bool[26];

        foreach (var c in sentence)
        {
            seen[c - 'a'] = true;
        }

        return seen.All(letter => letter);
    }

    public static int MissingNumber(int[] nums)
    {
        // https://leetcode.com/problems/missing-number/
        HashSet<int> set = [.. nums];

        for (var i = 0; i <= nums.Length; i++)
        {
            if (!set.Contains(i)) return i;
        }

        return 0;
    }

    public static int CountElements(int[] arr)
    {
        // https://leetcode.com/problems/counting-elements/
        // Count the elements x for which x + 1 is also in arr (duplicates are counted separately).
        HashSet<int> set = [.. arr];
        return arr.Count(x => set.Contains(x + 1));
    }
}
