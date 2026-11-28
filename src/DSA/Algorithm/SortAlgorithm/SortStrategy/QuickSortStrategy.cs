namespace DSA.Algorithm.SortAlgorithm.SortStrategy;

public class QuickSortStrategy : ISortStrategy
{
    public List<int> GetSortList(List<int> data)
    {
        QuickSort(data, 0, data.Count - 1);
        return data;
    }

    // Put a pivot in its final position, then sort the items on each side of it. O(n log n) on average.
    private static void QuickSort(List<int> data, int left, int right)
    {
        if (left >= right) return;

        var pivotIndex = Partition(data, left, right);
        QuickSort(data, left, pivotIndex - 1);
        QuickSort(data, pivotIndex + 1, right);
    }

    // Uses data[start] as the pivot: moves every smaller item to its left and returns the pivot's final index.
    private static int Partition(List<int> data, int start, int end)
    {
        var pivot = data[start];
        var swapIndex = start;

        for (var i = start + 1; i <= end; i++)
        {
            if (data[i] < pivot)
            {
                swapIndex++;
                (data[swapIndex], data[i]) = (data[i], data[swapIndex]);
            }
        }

        (data[start], data[swapIndex]) = (data[swapIndex], data[start]);
        return swapIndex;
    }
}
