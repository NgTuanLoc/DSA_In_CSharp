using static DSA.Utils;

namespace DSA.LeetCode.Heap;

public static class HeapExample
{
    public static void Run()
    {
        Header("Max heap (DSA.DataStructure.Heap)");
        var heap = new DataStructure.Heap();
        foreach (var value in new[] { 3, 5, 8, 15, 17, 4 })
        {
            heap.Insert(value);
        }

        Print(heap.ToList());
        Print(heap.ExtractMax());
        Print(heap.ToList());

        Header("Heap problems");
        Print(HeapSolution.LastStoneWeight([2, 7, 4, 1, 8, 1]));
        Print(HeapSolution.LastStoneWeight([1]));
        Print(HeapSolution.HalveArray([5, 19, 8, 1]));
        Print(HeapSolution.HalveArray([3, 8, 20]));
        Print(HeapSolution.MinStoneSum([5, 4, 9], 2));
        Print(HeapSolution.MinStoneSum([4, 3, 6, 7], 3));
        Print(HeapSolution.ConnectSticks([2, 4, 3]));
        Print(HeapSolution.ConnectSticks([1, 8, 3, 5]));

        Header("Top K");
        Print(TopK.TopKFrequent([1, 1, 1, 2, 2, 3], 2));
        Print(TopK.TopKFrequent([1, 2, 1, 2, 1, 2, 3, 1, 3, 2], 2));
        Print(TopK.FindClosestElements([1, 2, 3, 4, 5], 4, 3));
        Print(TopK.FindClosestElements([1, 1, 2, 3, 4, 5], 4, -1));
        Print(TopK.FindKthLargest([3, 2, 1, 5, 6, 4], 2));
        Print(TopK.FindKthLargest([3, 2, 3, 1, 2, 4, 5, 5, 6], 4));
        Print(TopK.KClosest([[1, 3], [-2, 2]], 1));
        Print(TopK.KClosest([[3, 3], [5, -1], [-2, 4]], 2));

        Header("Kth Largest Element in a Stream");
        var scores = new KthLargest(3, [4, 5, 8, 2]);
        Print(scores.Add(3));
        Print(scores.Add(5));
        Print(scores.Add(10));
        Print(scores.Add(9));
        Print(scores.Add(4));
    }
}
