namespace DSA.LeetCode.Heap;

// PriorityQueue<TElement, TPriority> is a min-heap; enqueueing with a negated priority makes it act as a max-heap.
public static class HeapSolution
{
    // https://leetcode.com/problems/last-stone-weight/
    public static int LastStoneWeight(int[] stones)
    {
        PriorityQueue<int, int> heap = new();

        foreach (var stone in stones)
        {
            heap.Enqueue(stone, -stone);
        }

        while (heap.Count > 1)
        {
            var remaining = Math.Abs(heap.Dequeue() - heap.Dequeue());
            heap.Enqueue(remaining, -remaining);
        }

        return heap.Count != 0 ? heap.Dequeue() : 0;
    }

    // https://leetcode.com/problems/minimum-operations-to-halve-array-sum/
    public static int HalveArray(int[] nums)
    {
        PriorityQueue<double, double> heap = new();
        double target = 0;

        foreach (var num in nums)
        {
            target += num;
            heap.Enqueue(num, -num);
        }

        target /= 2;

        var operations = 0;
        while (target > 0)
        {
            var half = heap.Dequeue() / 2;
            target -= half;
            heap.Enqueue(half, -half);
            operations++;
        }

        return operations;
    }

    // https://leetcode.com/problems/remove-stones-to-minimize-the-total/
    public static int MinStoneSum(int[] piles, int k)
    {
        PriorityQueue<int, int> heap = new();
        var total = 0;

        foreach (var pile in piles)
        {
            heap.Enqueue(pile, -pile);
            total += pile;
        }

        for (var i = 0; i < k && heap.Count != 0; i++)
        {
            var largest = heap.Dequeue();
            var removed = largest / 2;
            total -= removed;
            heap.Enqueue(largest - removed, -(largest - removed));
        }

        return total;
    }

    // https://leetcode.com/problems/minimum-cost-to-connect-sticks/
    public static int ConnectSticks(int[] sticks)
    {
        PriorityQueue<int, int> heap = new();
        var cost = 0;

        foreach (var stick in sticks)
        {
            heap.Enqueue(stick, stick);
        }

        while (heap.Count > 1)
        {
            var combined = heap.Dequeue() + heap.Dequeue();
            heap.Enqueue(combined, combined);
            cost += combined;
        }

        return cost;
    }
}
