using DSA.Algorithm.SortAlgorithm.SortStrategy;

namespace DSA.Algorithm.SortAlgorithm;

// Strategy pattern context: the sorting algorithm can be swapped at runtime.
public class SortContext(ISortStrategy initialStrategy)
{
    private ISortStrategy _strategy = initialStrategy;

    public void SetSortStrategy(ISortStrategy strategy) => _strategy = strategy;

    // Sorts a copy, so the caller's list keeps its original order.
    public List<int> Sort(IEnumerable<int> data) => _strategy.GetSortList([.. data]);
}
