namespace DSA.Algorithm.SortAlgorithm.SortStrategy;

public class BubbleSortStrategy : ISortStrategy
{
    // Swap adjacent out-of-order pairs; after pass i the largest i + 1 items are in their final place. O(n^2).
    public List<int> GetSortList(List<int> data)
    {
        var n = data.Count;
        for (var i = 0; i < n - 1; i++)
        {
            for (var j = 0; j < n - i - 1; j++)
            {
                if (data[j] > data[j + 1])
                {
                    (data[j], data[j + 1]) = (data[j + 1], data[j]);
                }
            }
        }

        return data;
    }
}
