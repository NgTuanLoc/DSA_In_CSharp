using DSA.Algorithm.DynamicProgramming;

namespace DSA.Tests.Algorithm;

public class FibonacciTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(10, 55)]
    [InlineData(30, 832040)]
    public void MemoizedAndTabulated_ForN_ReturnTheNthFibonacciNumber(int n, int expected)
    {
        Assert.Equal(expected, Fibonacci.Memoized(n));
        Assert.Equal(expected, Fibonacci.Tabulated(n));
    }
}
