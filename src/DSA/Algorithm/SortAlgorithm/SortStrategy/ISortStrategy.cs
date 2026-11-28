namespace DSA.Algorithm.SortAlgorithm.SortStrategy;

public interface ISortStrategy
{
    // Returns the data sorted ascending. Implementations may reorder the given list in place.
    List<int> GetSortList(List<int> data);
}
