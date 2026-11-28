using DSA.DataStructure;

namespace DSA.Tests.DataStructure;

public class LinkedListTests
{
    private static LinkedList ListOf(params int[] values)
    {
        var list = new LinkedList();
        foreach (var value in values) list.Push(value);
        return list;
    }

    [Fact]
    public void Push_ToEmptyList_CreatesHeadAndTail()
    {
        var list = ListOf(10);

        Assert.Equal([10], list.ToList());
    }

    [Fact]
    public void Push_MultipleValues_AppendsToEnd()
    {
        var list = ListOf(10, 20, 30);

        Assert.Equal([10, 20, 30], list.ToList());
    }

    [Fact]
    public void Pop_EmptyList_ReturnsNull()
    {
        var list = new LinkedList();

        Assert.Null(list.Pop());
    }

    [Fact]
    public void Pop_SingleElement_EmptiesTheList()
    {
        var list = ListOf(10);

        var popped = list.Pop();
        list.Push(20);

        Assert.Equal(10, popped?.Value);
        Assert.Equal([20], list.ToList());
    }

    [Fact]
    public void Pop_MultipleElements_RemovesAndReturnsLastNode()
    {
        var list = ListOf(10, 20, 30);

        var popped = list.Pop();

        Assert.Equal(30, popped?.Value);
        Assert.Equal([10, 20], list.ToList());
    }

    [Fact]
    public void Insert_AtPosition0_InsertsAtHead()
    {
        var list = ListOf(10, 20);

        list.Insert(0, 5);

        Assert.Equal([5, 10, 20], list.ToList());
    }

    [Fact]
    public void Insert_InTheMiddle_InsertsAtThatPosition()
    {
        var list = ListOf(10, 20, 30);

        list.Insert(2, 15);

        Assert.Equal([10, 20, 15, 30], list.ToList());
    }

    [Fact]
    public void Insert_AtEnd_AppendsAndMovesTail()
    {
        var list = ListOf(10, 20);

        list.Insert(2, 25);
        list.Push(30);

        Assert.Equal([10, 20, 25, 30], list.ToList());
    }

    [Fact]
    public void Insert_AtPosition0OnEmptyList_CreatesHead()
    {
        var list = new LinkedList();

        list.Insert(0, 10);
        list.Push(20);

        Assert.Equal([10, 20], list.ToList());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void Insert_OutOfRange_DoesNothing(int position)
    {
        var list = ListOf(10, 20);

        list.Insert(position, 99);

        Assert.Equal([10, 20], list.ToList());
    }

    [Fact]
    public void Remove_AtPosition0_RemovesHead()
    {
        var list = ListOf(10, 20, 30);

        list.Remove(0);

        Assert.Equal([20, 30], list.ToList());
    }

    [Fact]
    public void Remove_FromMiddle_RemovesElement()
    {
        var list = ListOf(10, 20, 30);

        list.Remove(1);

        Assert.Equal([10, 30], list.ToList());
    }

    [Fact]
    public void Remove_LastElement_MovesTail()
    {
        var list = ListOf(10, 20, 30);

        list.Remove(2);
        list.Push(40);

        Assert.Equal([10, 20, 40], list.ToList());
    }

    [Fact]
    public void Remove_OnlyElement_EmptiesTheList()
    {
        var list = ListOf(10);

        list.Remove(0);
        list.Push(20);

        Assert.Equal([20], list.ToList());
    }

    [Fact]
    public void Remove_EmptyList_DoesNothing()
    {
        var list = new LinkedList();

        list.Remove(0);

        Assert.Equal(0, list.GetLinkedListLength());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    [InlineData(5)]
    public void Remove_InvalidPosition_DoesNothing(int position)
    {
        var list = ListOf(10, 20);

        list.Remove(position);

        Assert.Equal([10, 20], list.ToList());
    }

    [Fact]
    public void GetLinkedListLength_EmptyList_ReturnsZero()
    {
        Assert.Equal(0, new LinkedList().GetLinkedListLength());
    }

    [Fact]
    public void GetLinkedListLength_WithElements_ReturnsCorrectCount()
    {
        Assert.Equal(5, ListOf(1, 2, 3, 4, 5).GetLinkedListLength());
    }
}

public class NodeTests
{
    [Fact]
    public void Node_Constructor_SetsValue()
    {
        var node = new Node(42);

        Assert.Equal(42, node.Value);
        Assert.Null(node.Next);
    }

    [Fact]
    public void Node_LinkedNodes_PointCorrectly()
    {
        var node1 = new Node(10);
        var node2 = new Node(20);
        node1.Next = node2;

        Assert.Equal(node2, node1.Next);
        Assert.Equal(20, node1.Next.Value);
    }
}
