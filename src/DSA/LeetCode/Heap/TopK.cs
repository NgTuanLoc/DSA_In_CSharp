namespace DSA.LeetCode.Heap;

public static class TopK
{
    // https://leetcode.com/problems/top-k-frequent-elements/
    public static int[] TopKFrequent(int[] nums, int k)
    {
        Dictionary<int, int> counts = [];
        foreach (var num in nums)
        {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        PriorityQueue<int, int> heap = new(); // most frequent first
        foreach (var (num, count) in counts)
        {
            heap.Enqueue(num, -count);
        }

        var result = new int[k];
        for (var i = k - 1; i >= 0; i--)
        {
            result[i] = heap.Dequeue();
        }

        return result;
    }

    // https://leetcode.com/problems/find-k-closest-elements/
    public static IList<int> FindClosestElements(int[] arr, int k, int x)
    {
        // Closest first; on equal distance the smaller value wins, so the value is the tie-breaker.
        PriorityQueue<int, (int Distance, int Value)> heap = new();
        foreach (var num in arr)
        {
            heap.Enqueue(num, (Math.Abs(num - x), num));
        }

        List<int> result = [];
        for (var i = 0; i < k; i++)
        {
            result.Add(heap.Dequeue());
        }

        result.Sort();
        return result;
    }

    // https://leetcode.com/problems/kth-largest-element-in-an-array/
    public static int FindKthLargest(int[] nums, int k)
    {
        PriorityQueue<int, int> heap = new(); // largest first
        foreach (var num in nums)
        {
            heap.Enqueue(num, -num);
        }

        for (var i = 1; i < k; i++)
        {
            heap.Dequeue();
        }

        return heap.Dequeue();
    }

    // https://leetcode.com/problems/k-closest-points-to-origin/
    public static int[][] KClosest(int[][] points, int k)
    {
        // Comparing squared distances avoids the square root and keeps the math in integers.
        PriorityQueue<int[], int> heap = new();
        foreach (var point in points)
        {
            heap.Enqueue(point, point[0] * point[0] + point[1] * point[1]);
        }

        var result = new int[k][];
        for (var i = k - 1; i >= 0; i--)
        {
            result[i] = heap.Dequeue();
        }

        return result;
    }
}

// https://leetcode.com/problems/kth-largest-element-in-a-stream/
// A min-heap of the k largest values seen so far: its top is the k-th largest.
public class KthLargest
{
    private readonly int _k;
    private readonly PriorityQueue<int, int> _minHeap = new();

    public KthLargest(int k, int[] nums)
    {
        _k = k;

        foreach (var num in nums)
        {
            Add(num);
        }
    }

    public int Add(int val)
    {
        _minHeap.Enqueue(val, val);

        if (_minHeap.Count > _k)
        {
            _minHeap.Dequeue();
        }

        return _minHeap.Peek();
    }
}
