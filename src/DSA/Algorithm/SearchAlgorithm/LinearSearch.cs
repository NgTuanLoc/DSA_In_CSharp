namespace DSA.Algorithm.SearchAlgorithm;

public static class LinearSearch
{
    // Returns the index of the first occurrence of target, or -1 when it is absent. O(n).
    public static int Search(IReadOnlyList<int> data, int target)
    {
        for (var i = 0; i < data.Count; i++)
        {
            if (data[i] == target) return i;
        }

        return -1;
    }
}
