namespace DSA.Tests;

public class UtilsTests
{
    [Fact]
    public void Format_RendersValuesCollectionsListsAndTrees()
    {
        Assert.Equal("null", Utils.Format(null));
        Assert.Equal("\"abc\"", Utils.Format("abc"));
        Assert.Equal("'x'", Utils.Format('x'));
        Assert.Equal("1.5", Utils.Format(1.5));
        Assert.Equal("[[1, 2], [], [3]]", Utils.Format(new List<int[]> { new[] { 1, 2 }, Array.Empty<int>(), new[] { 3 } }));
        Assert.Equal("1 -> 2 -> 3", Utils.Format(Utils.BuildLinkedList([1, 2, 3])));
        Assert.Equal("[1,null,2]", Utils.Format(Utils.BuildBinaryTree([1, null, 2])));
    }
}
