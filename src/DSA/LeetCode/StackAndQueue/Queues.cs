namespace DSA.LeetCode.StackAndQueue;

// https://leetcode.com/problems/number-of-recent-calls/
public class RecentCounter
{
    private readonly Queue<int> _requests = new();

    // Returns how many requests happened in the inclusive range [t - 3000, t].
    public int Ping(int t)
    {
        while (_requests.Count != 0 && _requests.Peek() < t - 3000)
        {
            _requests.Dequeue();
        }

        _requests.Enqueue(t);
        return _requests.Count;
    }
}

// https://leetcode.com/problems/moving-average-from-data-stream/
public class MovingAverage(int size)
{
    private readonly Queue<int> _window = new();
    private double _sum;

    public double Next(int val)
    {
        if (_window.Count == size)
        {
            _sum -= _window.Dequeue();
        }

        _window.Enqueue(val);
        _sum += val;
        return _sum / _window.Count;
    }
}
