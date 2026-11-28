using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using DSA.LeetCode.LinkedList;
using DSA.LeetCode.TreesAndGraphs;

namespace DSA;

// Shared helpers: build linked lists and trees from arrays, and print results in the Example.cs demos.
public static class Utils
{
    public static void Header(string title) => Console.WriteLine($"{Environment.NewLine}== {title} ==");

    // Prints the call together with its result, e.g.  TwoPointers.CheckPalindrome("racecar") => True
    public static void Print(object? value, [CallerArgumentExpression(nameof(value))] string expression = "") =>
        Console.WriteLine($"{expression} => {Format(value)}");

    public static string Format(object? value) => value switch
    {
        null => "null",
        string text => $"\"{text}\"",
        char c => $"'{c}'",
        ListNode head => ListToString(head),
        TreeNode root => TreeToString(root),
        IEnumerable items => $"[{string.Join(", ", items.Cast<object?>().Select(Format))}]",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "",
    };

    public static ListNode BuildLinkedList(IReadOnlyList<int> values)
    {
        var head = new ListNode(values[0]);
        var tail = head;

        for (var i = 1; i < values.Count; i++)
        {
            tail.Next = new ListNode(values[i]);
            tail = tail.Next;
        }

        return head;
    }

    // e.g. "1 -> 2 -> 3". Do not call it on a list with a cycle.
    public static string ListToString(ListNode? head)
    {
        List<int> values = [];
        for (var node = head; node != null; node = node.Next) values.Add(node.Value);
        return string.Join(" -> ", values);
    }

    /// <summary>
    /// Builds a binary tree from its level-order array representation (LeetCode style).
    /// Example: [10,5,15,3,7,null,18] creates:
    ///       10
    ///      /  \
    ///     5    15
    ///    / \     \
    ///   3   7    18
    /// </summary>
    /// <param name="values">Array of nullable integers representing the tree in level-order</param>
    /// <returns>Root node of the constructed tree, or null if array is empty</returns>
    public static TreeNode? BuildBinaryTree(int?[] values)
    {
        if (values.Length == 0 || values[0] == null) return null;

        TreeNode root = new(values[0]!.Value);
        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        var i = 1;
        while (queue.Count > 0 && i < values.Length)
        {
            var current = queue.Dequeue();

            if (i < values.Length && values[i].HasValue)
            {
                current.Left = new TreeNode(values[i]!.Value);
                queue.Enqueue(current.Left);
            }
            i++;

            if (i < values.Length && values[i].HasValue)
            {
                current.Right = new TreeNode(values[i]!.Value);
                queue.Enqueue(current.Right);
            }
            i++;
        }

        return root;
    }

    // The tree as a level-order array string, e.g. "[10,5,15,3,7,null,18]".
    public static string TreeToString(TreeNode? root)
    {
        if (root == null) return "[]";

        List<string> result = [];
        Queue<TreeNode?> queue = new();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == null)
            {
                result.Add("null");
                continue;
            }

            result.Add(current.Val.ToString(CultureInfo.InvariantCulture));
            queue.Enqueue(current.Left);
            queue.Enqueue(current.Right);
        }

        while (result.Count > 0 && result[^1] == "null")
        {
            result.RemoveAt(result.Count - 1);
        }

        return $"[{string.Join(",", result)}]";
    }

    /// <summary>
    /// Builds a BST by inserting each value using standard BST ordering rules (duplicates are skipped).
    /// Example: [5,3,7,1,4] creates:
    ///       5
    ///      / \
    ///     3   7
    ///    / \
    ///   1   4
    /// </summary>
    public static TreeNode? BuildBinarySearchTree(int[] values)
    {
        TreeNode? root = null;
        foreach (var value in values)
        {
            root = InsertBST(root, value);
        }

        return root;
    }

    private static TreeNode InsertBST(TreeNode? node, int value)
    {
        if (node == null) return new TreeNode(value);
        if (value < node.Val) node.Left = InsertBST(node.Left, value);
        else if (value > node.Val) node.Right = InsertBST(node.Right, value);
        return node;
    }

    // Finds the node holding value (breadth-first), or null.
    public static TreeNode? FindTreeNode(TreeNode? root, int value)
    {
        if (root == null) return null;

        Queue<TreeNode> queue = new();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current.Val == value) return current;

            if (current.Left != null) queue.Enqueue(current.Left);
            if (current.Right != null) queue.Enqueue(current.Right);
        }

        return null;
    }
}
