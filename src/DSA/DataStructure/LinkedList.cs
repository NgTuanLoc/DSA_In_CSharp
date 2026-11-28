namespace DSA.DataStructure;

public class Node(int value)
{
    public int Value { get; set; } = value;
    public Node? Next { get; set; }
}

// Singly linked list with head and tail pointers. Positions are 0-based, like List<T>.
public class LinkedList
{
    private Node? _head;
    private Node? _tail;

    // Appends to the end. O(1).
    public void Push(int value)
    {
        var node = new Node(value);

        if (_tail == null) _head = node;
        else _tail.Next = node;

        _tail = node;
    }

    // Removes and returns the last node, or null when the list is empty. O(n).
    public Node? Pop()
    {
        if (_head == null) return null;

        var popped = _tail!;
        if (_head == _tail)
        {
            _head = _tail = null;
            return popped;
        }

        var newTail = _head;
        while (newTail.Next != _tail) newTail = newTail.Next!;

        newTail.Next = null;
        _tail = newTail;
        return popped;
    }

    // Inserts value so that it ends up at position; positions past the end are ignored.
    public void Insert(int position, int value)
    {
        if (position == 0)
        {
            _head = new Node(value) { Next = _head };
            _tail ??= _head;
            return;
        }

        var previous = NodeAt(position - 1);
        if (previous == null) return;

        previous.Next = new Node(value) { Next = previous.Next };
        if (previous == _tail) _tail = previous.Next;
    }

    // Removes the node at position; positions outside the list are ignored.
    public void Remove(int position)
    {
        if (_head == null) return;

        if (position == 0)
        {
            _head = _head.Next;
            if (_head == null) _tail = null;
            return;
        }

        var previous = NodeAt(position - 1);
        if (previous?.Next == null) return;

        if (previous.Next == _tail) _tail = previous;
        previous.Next = previous.Next.Next;
    }

    public int GetLinkedListLength()
    {
        var count = 0;
        for (var node = _head; node != null; node = node.Next) count++;
        return count;
    }

    public List<int> ToList()
    {
        List<int> values = [];
        for (var node = _head; node != null; node = node.Next) values.Add(node.Value);
        return values;
    }

    public void Print() => Console.WriteLine(string.Join(" -> ", ToList()));

    private Node? NodeAt(int position)
    {
        if (position < 0) return null;

        var node = _head;
        for (var i = 0; i < position && node != null; i++) node = node.Next;
        return node;
    }
}
