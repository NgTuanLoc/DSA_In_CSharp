namespace DSA.Tests;

public class DemosTests
{
    // The Example.cs demos are live code, so run every one of them: a demo that throws fails here.
    [Fact]
    public void EveryDemo_Runs_AndPrintsResults()
    {
        var original = Console.Out;
        using var output = new StringWriter();
        Console.SetOut(output);

        try
        {
            foreach (var run in Demos.All.Values) run();
        }
        finally
        {
            Console.SetOut(original);
        }

        Assert.Contains("TwoPointers.CheckPalindrome(\"racecar\") => True", output.ToString());
        Assert.Contains("Generation.Combine(4, 2) => [[1, 2], [1, 3], [1, 4], [2, 3], [2, 4], [3, 4]]", output.ToString());
    }
}
