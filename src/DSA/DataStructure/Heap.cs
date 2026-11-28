namespace DSA.DataStructure;

// Max-heap stored in a list: the children of index i are 2i + 1 and 2i + 2, its parent is (i - 1) / 2.
public class Heap
{
    private readonly List<int> _data = [];

    public int Count => _data.Count;

    public bool IsEmpty => _data.Count == 0;

    public void Insert(int value)
    {
        _data.Add(value);
        BubbleUp();
    }

    public int Peek() => IsEmpty ? throw new InvalidOperationException("Heap is empty") : _data[0];

    public int ExtractMax()
    {
        var max = Peek();
        _data[0] = _data[^1];
        _data.RemoveAt(_data.Count - 1);

        if (!IsEmpty) BubbleDown();

        return max;
    }

    public List<int> ToList() => [.. _data];

    public void Clear() => _data.Clear();

    // Swap the newly added last item with its parent until the parent is not smaller.
    private void BubbleUp()
    {
        var index = _data.Count - 1;
        while (index > 0)
        {
            var parent = (index - 1) / 2;
            if (_data[parent] >= _data[index]) break;

            (_data[parent], _data[index]) = (_data[index], _data[parent]);
            index = parent;
        }
    }

    // Swap the root down with its larger child until both children are not larger.
    private void BubbleDown()
    {
        var index = 0;
        while (true)
        {
            var left = 2 * index + 1;
            var right = left + 1;
            var largest = index;

            if (left < _data.Count && _data[left] > _data[largest]) largest = left;
            if (right < _data.Count && _data[right] > _data[largest]) largest = right;
            if (largest == index) break;

            (_data[index], _data[largest]) = (_data[largest], _data[index]);
            index = largest;
        }
    }
}
