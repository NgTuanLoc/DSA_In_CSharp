using DSA.Algorithm.SearchAlgorithm;

namespace DSA.Tests.Algorithm;

public class BinarySearchTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 1)]
    [InlineData(7, 3)]
    [InlineData(11, 5)]
    [InlineData(13, 6)]
    public void BinarySearch_TargetPresent_ReturnsItsIndex(int target, int expected)
    {
        var data = new List<int> { 1, 3, 5, 7, 9, 11, 13 };

        Assert.Equal(expected, BinarySearch.Search(data, target));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    [InlineData(14)]
    public void BinarySearch_TargetMissing_ReturnsNegativeOne(int target)
    {
        var data = new List<int> { 1, 3, 5, 7, 9, 11, 13 };

        Assert.Equal(-1, BinarySearch.Search(data, target));
    }

    [Fact]
    public void BinarySearch_SingleElement_Found_ReturnsZero()
    {
        Assert.Equal(0, BinarySearch.Search([5], 5));
    }

    [Fact]
    public void BinarySearch_SingleElement_NotFound_ReturnsNegativeOne()
    {
        Assert.Equal(-1, BinarySearch.Search([5], 10));
    }

    [Theory]
    [InlineData(3, 0)]
    [InlineData(9, 1)]
    public void BinarySearch_TwoElements_FindsEither(int target, int expected)
    {
        Assert.Equal(expected, BinarySearch.Search([3, 9], target));
    }

    [Fact]
    public void BinarySearch_EmptyList_ReturnsNegativeOne()
    {
        Assert.Equal(-1, BinarySearch.Search([], 5));
    }

    [Fact]
    public void BinarySearch_LargeArray_FindsEveryElement()
    {
        var data = Enumerable.Range(0, 100).ToList();

        Assert.All(data, value => Assert.Equal(value, BinarySearch.Search(data, value)));
    }
}

public class LinearSearchTests
{
    [Fact]
    public void LinearSearch_TargetAtBeginning_ReturnsZero()
    {
        var data = new List<int> { 5, 2, 8, 1, 9 };
        var result = LinearSearch.Search(data, 5);

        Assert.Equal(0, result);
    }

    [Fact]
    public void LinearSearch_TargetAtEnd_ReturnsLastIndex()
    {
        var data = new List<int> { 5, 2, 8, 1, 9 };
        var result = LinearSearch.Search(data, 9);

        Assert.Equal(4, result);
    }

    [Fact]
    public void LinearSearch_TargetInMiddle_ReturnsCorrectIndex()
    {
        var data = new List<int> { 5, 2, 8, 1, 9 };
        var result = LinearSearch.Search(data, 8);

        Assert.Equal(2, result);
    }

    [Fact]
    public void LinearSearch_TargetNotFound_ReturnsNegativeOne()
    {
        var data = new List<int> { 5, 2, 8, 1, 9 };
        var result = LinearSearch.Search(data, 10);

        Assert.Equal(-1, result);
    }

    [Fact]
    public void LinearSearch_EmptyList_ReturnsNegativeOne()
    {
        var data = new List<int>();
        var result = LinearSearch.Search(data, 5);

        Assert.Equal(-1, result);
    }

    [Fact]
    public void LinearSearch_SingleElement_Found_ReturnsZero()
    {
        var data = new List<int> { 7 };
        var result = LinearSearch.Search(data, 7);

        Assert.Equal(0, result);
    }

    [Fact]
    public void LinearSearch_SingleElement_NotFound_ReturnsNegativeOne()
    {
        var data = new List<int> { 7 };
        var result = LinearSearch.Search(data, 5);

        Assert.Equal(-1, result);
    }

    [Fact]
    public void LinearSearch_UnsortedArray_FindsTarget()
    {
        var data = new List<int> { 100, 3, 99, 42, 7, 1, 88 };
        var result = LinearSearch.Search(data, 42);

        Assert.Equal(3, result);
    }

    [Fact]
    public void LinearSearch_DuplicateElements_ReturnsFirstOccurrence()
    {
        var data = new List<int> { 5, 3, 5, 5, 2 };
        var result = LinearSearch.Search(data, 5);

        Assert.Equal(0, result);
    }

    [Fact]
    public void LinearSearch_NegativeNumbers_FindsCorrectly()
    {
        var data = new List<int> { -5, -2, 0, 3, 8 };
        var result = LinearSearch.Search(data, -2);

        Assert.Equal(1, result);
    }

    [Fact]
    public void LinearSearch_LargeArray_FindsElement()
    {
        var data = Enumerable.Range(0, 1000).ToList();
        var result = LinearSearch.Search(data, 500);

        Assert.Equal(500, result);
    }
}
