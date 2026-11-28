namespace DSA.Algorithm.SortAlgorithm.SortStrategy;

public class InsertionSortStrategy : ISortStrategy
{
    // Grow a sorted prefix: shift larger items right, then drop the key into the gap. O(n^2), O(n) when nearly sorted.
    public List<int> GetSortList(List<int> data)
    {
        for (var i = 1; i < data.Count; i++)
        {
            var key = data[i];
            var j = i - 1;

            while (j >= 0 && data[j] > key)
            {
                data[j + 1] = data[j];
                j--;
            }

            data[j + 1] = key;
        }

        return data;
    }
}
