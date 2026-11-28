using DSA.DataStructure;

namespace DSA.Tests.DataStructure;

public class BinarySearchTreeTests
{
    //        10
    //       /  \
    //      6    15
    //     / \     \
    //    3   8     20
    private static BinarySearchTree BuildSampleTree()
    {
        var tree = new BinarySearchTree();
        foreach (var value in new[] { 10, 6, 15, 3, 8, 20 }) tree.Insert(value);
        return tree;
    }

    [Fact]
    public void Traversals_OnSampleTree_ReturnExpectedOrders()
    {
        var tree = BuildSampleTree();

        Assert.Equal([10, 6, 15, 3, 8, 20], tree.Bfs());
        Assert.Equal([10, 6, 3, 8, 15, 20], tree.DfsPreOrder());
        Assert.Equal([3, 6, 8, 10, 15, 20], tree.DfsInOrder());
        Assert.Equal([3, 8, 6, 20, 15, 10], tree.DfsPostOrder());
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(8, true)]
    [InlineData(20, true)]
    [InlineData(7, false)]
    [InlineData(100, false)]
    public void Find_OnSampleTree_ReportsWhetherValueExists(int value, bool expected)
    {
        Assert.Equal(expected, BuildSampleTree().Find(value));
    }

    [Fact]
    public void Insert_Duplicate_IsIgnored()
    {
        var tree = BuildSampleTree();

        tree.Insert(8);

        Assert.Equal([3, 6, 8, 10, 15, 20], tree.DfsInOrder());
    }

    [Fact]
    public void EmptyTree_FindsNothingAndTraversesToEmptyLists()
    {
        var tree = new BinarySearchTree();

        Assert.False(tree.Find(1));
        Assert.Empty(tree.Bfs());
        Assert.Empty(tree.DfsPreOrder());
        Assert.Empty(tree.DfsInOrder());
        Assert.Empty(tree.DfsPostOrder());
    }
}
