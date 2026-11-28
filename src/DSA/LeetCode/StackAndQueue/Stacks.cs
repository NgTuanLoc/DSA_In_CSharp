namespace DSA.LeetCode.StackAndQueue;

public static class Stacks
{
    // https://leetcode.com/problems/valid-parentheses/
    public static bool IsValid(string s)
    {
        Dictionary<char, char> closing = new() { ['('] = ')', ['['] = ']', ['{'] = '}' };
        Stack<char> stack = new();

        foreach (var c in s)
        {
            if (closing.ContainsKey(c)) stack.Push(c);
            else if (stack.Count == 0 || closing[stack.Pop()] != c) return false;
        }

        return stack.Count == 0;
    }

    // https://leetcode.com/problems/remove-all-adjacent-duplicates-in-string/
    public static string RemoveDuplicates(string s)
    {
        Stack<char> stack = new();

        foreach (var c in s)
        {
            if (stack.Count != 0 && stack.Peek() == c) stack.Pop();
            else stack.Push(c);
        }

        return new string([.. stack.Reverse()]); // a stack enumerates top first
    }

    // https://leetcode.com/problems/backspace-string-compare/
    public static bool BackspaceCompare(string s, string t) => ApplyBackspaces(s).SequenceEqual(ApplyBackspaces(t));

    // The text left after typing s, where '#' is a backspace.
    private static Stack<char> ApplyBackspaces(string s)
    {
        Stack<char> stack = new();

        foreach (var c in s)
        {
            if (c != '#') stack.Push(c);
            else if (stack.Count != 0) stack.Pop();
        }

        return stack;
    }

    // https://leetcode.com/problems/simplify-path/
    public static string SimplifyPath(string path)
    {
        Stack<string> stack = new();

        foreach (var part in path.Split('/'))
        {
            if (part is "" or ".") continue;

            if (part != "..") stack.Push(part);
            else if (stack.Count != 0) stack.Pop();
        }

        return "/" + string.Join('/', stack.Reverse());
    }

    // https://leetcode.com/problems/make-the-string-great/
    public static string MakeGood(string s)
    {
        Stack<char> stack = new();

        foreach (var c in s)
        {
            // 'a' and 'A' differ by exactly 32 in ASCII.
            if (stack.Count != 0 && Math.Abs(stack.Peek() - c) == 32) stack.Pop();
            else stack.Push(c);
        }

        return new string([.. stack.Reverse()]);
    }
}
