namespace DSA.Algorithm.SortAlgorithm.SortStrategy;

public class MergeSortStrategy : ISortStrategy
{
    public List<int> GetSortList(List<int> data) => MergeSort(data);

    // Split in half, sort each half recursively, then merge the two sorted halves. O(n log n).
    private static List<int> MergeSort(List<int> data)
    {
        if (data.Count <= 1) return data;

        var mid = data.Count / 2;
        return Merge(MergeSort(data[..mid]), MergeSort(data[mid..]));
    }

    private static List<int> Merge(List<int> left, List<int> right)
    {
        List<int> merged = new(left.Count + right.Count);
        var i = 0;
        var j = 0;

        while (i < left.Count && j < right.Count)
        {
            if (left[i] <= right[j]) merged.Add(left[i++]);
            else merged.Add(right[j++]);
        }

        merged.AddRange(left[i..]);
        merged.AddRange(right[j..]);
        return merged;
    }
}
