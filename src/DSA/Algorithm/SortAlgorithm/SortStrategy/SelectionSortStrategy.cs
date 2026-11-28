namespace DSA.Algorithm.SortAlgorithm.SortStrategy;

public class SelectionSortStrategy : ISortStrategy
{
    // Find the smallest remaining item and swap it into position i. O(n^2).
    public List<int> GetSortList(List<int> data)
    {
        var n = data.Count;
        for (var i = 0; i < n - 1; i++)
        {
            var minIndex = i;
            for (var j = i + 1; j < n; j++)
            {
                if (data[j] < data[minIndex]) minIndex = j;
            }

            (data[i], data[minIndex]) = (data[minIndex], data[i]);
        }

        return data;
    }
}
