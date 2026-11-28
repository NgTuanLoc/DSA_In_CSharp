namespace DSA.Algorithm.SortAlgorithm.SortStrategy;

public class RadixSortStrategy : ISortStrategy
{
    // LSD radix sort: distribute into buckets by each decimal digit, least significant first. O(d * n).
    // Negative numbers use mirrored buckets (9 - digit) and always come before the non-negative ones.
    public List<int> GetSortList(List<int> data)
    {
        var maxDigits = data.Count == 0 ? 0 : data.Max(DigitCount);

        for (var place = 0; place < maxDigits; place++)
        {
            var negatives = NewBuckets();
            var positives = NewBuckets();

            foreach (var num in data)
            {
                var digit = GetDigit(num, place);
                if (num < 0) negatives[9 - digit].Add(num);
                else positives[digit].Add(num);
            }

            data = [.. negatives.SelectMany(bucket => bucket), .. positives.SelectMany(bucket => bucket)];
        }

        return data;
    }

    private static List<int>[] NewBuckets() => [.. Enumerable.Range(0, 10).Select(_ => new List<int>())];

    private static int GetDigit(int num, int place) => (int)Math.Floor(Math.Abs(num) / Math.Pow(10, place)) % 10;

    private static int DigitCount(int num) => num == 0 ? 1 : (int)Math.Floor(Math.Log10(Math.Abs(num))) + 1;
}
