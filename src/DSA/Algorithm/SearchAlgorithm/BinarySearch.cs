namespace DSA.Algorithm.SearchAlgorithm;

public static class BinarySearch
{
    // Returns the index of target in the sorted data, or -1 when it is absent. O(log n).
    public static int Search(IReadOnlyList<int> data, int target)
    {
        var left = 0;
        var right = data.Count - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (data[mid] == target) return mid;
            if (data[mid] < target) left = mid + 1;
            else right = mid - 1;
        }

        return -1;
    }
}
