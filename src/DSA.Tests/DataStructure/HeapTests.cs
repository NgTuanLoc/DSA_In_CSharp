using DSA.DataStructure;

namespace DSA.Tests.DataStructure;

public class HeapTests
{
    [Fact]
    public void ExtractMax_AfterInserts_ReturnsValuesInDescendingOrder()
    {
        var heap = new Heap();
        foreach (var value in new[] { 3, 5, 8, 15, 17, 4, 8 }) heap.Insert(value);

        List<int> extracted = [];
        while (!heap.IsEmpty) extracted.Add(heap.ExtractMax());

        Assert.Equal([17, 15, 8, 8, 5, 4, 3], extracted);
    }

    [Fact]
    public void Peek_ReturnsMaxWithoutRemovingIt()
    {
        var heap = new Heap();
        heap.Insert(2);
        heap.Insert(9);
        heap.Insert(4);

        Assert.Equal(9, heap.Peek());
        Assert.Equal(3, heap.Count);
    }

    [Fact]
    public void PeekAndExtractMax_OnEmptyHeap_Throw()
    {
        var heap = new Heap();

        Assert.Throws<InvalidOperationException>(() => heap.Peek());
        Assert.Throws<InvalidOperationException>(() => heap.ExtractMax());
    }

    [Fact]
    public void Clear_RemovesEveryValue()
    {
        var heap = new Heap();
        heap.Insert(1);
        heap.Insert(2);

        heap.Clear();

        Assert.True(heap.IsEmpty);
        Assert.Empty(heap.ToList());
    }
}
