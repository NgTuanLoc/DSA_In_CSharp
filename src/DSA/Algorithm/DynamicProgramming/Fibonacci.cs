namespace DSA.Algorithm.DynamicProgramming;

// The n-th Fibonacci number in O(n) instead of the O(2^n) naive recursion.
public static class Fibonacci
{
    // Top-down: plain recursion plus a memo, so each sub-problem is solved once.
    public static int Memoized(int n)
    {
        var memo = new int?[n + 1];
        return Fib(n);

        int Fib(int i)
        {
            if (i < 2) return i;
            return memo[i] ??= Fib(i - 1) + Fib(i - 2);
        }
    }

    // Bottom-up: fill the table from the base cases upward.
    public static int Tabulated(int n)
    {
        if (n < 2) return n;

        var table = new int[n + 1];
        table[1] = 1;
        for (var i = 2; i <= n; i++)
        {
            table[i] = table[i - 1] + table[i - 2];
        }

        return table[n];
    }
}
