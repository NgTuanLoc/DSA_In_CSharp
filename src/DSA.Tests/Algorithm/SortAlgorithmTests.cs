using DSA.Algorithm.SortAlgorithm;
using DSA.Algorithm.SortAlgorithm.SortStrategy;

namespace DSA.Tests.Algorithm;

public class SortAlgorithmTests
{
    private static readonly ISortStrategy[] Strategies =
    [
        new BubbleSortStrategy(),
        new SelectionSortStrategy(),
        new InsertionSortStrategy(),
        new MergeSortStrategy(),
        new QuickSortStrategy(),
        new RadixSortStrategy(),
    ];

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 42 })]
    [InlineData(new[] { 4, 6, 9, 1, 2, -5, 3 })]
    [InlineData(new[] { 5, 1, 5, 1, 5 })]
    [InlineData(new[] { -10, -100, 0, 7, -1, 100, 33, -100 })]
    [InlineData(new[] { 1, 2, 3, 4, 5 })]
    [InlineData(new[] { 5, 4, 3, 2, 1 })]
    public void GetSortList_EveryStrategy_ReturnsAscendingOrder(int[] input)
    {
        int[] expected = [.. input.Order()];

        Assert.All(Strategies, strategy => Assert.Equal(expected, strategy.GetSortList([.. input])));
    }

    [Fact]
    public void Sort_AfterSwappingStrategy_SortsACopyOfTheInput()
    {
        List<int> data = [3, 1, 2];
        var context = new SortContext(new BubbleSortStrategy());
        context.SetSortStrategy(new MergeSortStrategy());

        var sorted = context.Sort(data);

        Assert.Equal([1, 2, 3], sorted);
        Assert.Equal([3, 1, 2], data);
    }
}
