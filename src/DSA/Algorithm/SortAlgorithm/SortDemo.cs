using System.Diagnostics;
using DSA.Algorithm.SortAlgorithm.SortStrategy;

namespace DSA.Algorithm.SortAlgorithm;

public static class SortDemo
{
    public static void Run()
    {
        List<int> data = [4, 6, 9, 1, 2, -5, 3];
        ISortStrategy[] strategies =
        [
            new BubbleSortStrategy(),
            new SelectionSortStrategy(),
            new InsertionSortStrategy(),
            new MergeSortStrategy(),
            new QuickSortStrategy(),
            new RadixSortStrategy(),
        ];

        Console.WriteLine($"Input: [{string.Join(", ", data)}]");
        var context = new SortContext(strategies[0]);

        foreach (var strategy in strategies)
        {
            context.SetSortStrategy(strategy);
            var stopwatch = Stopwatch.StartNew();
            var sorted = context.Sort(data);
            stopwatch.Stop();

            Console.WriteLine($"{strategy.GetType().Name,-22} [{string.Join(", ", sorted)}]  {stopwatch.Elapsed.TotalMicroseconds:F1} us");
        }
    }
}
