namespace DSA.LeetCode.TreesAndGraphs;

// Binary search tree problems: everything in a node's left subtree is smaller, everything in the right is larger.
public static class BinarySearchTree
{
    // https://leetcode.com/problems/range-sum-of-bst/
    public static int RangeSumBST(TreeNode? root, int low, int high)
    {
        if (root == null) return 0;

        var sum = root.Val >= low && root.Val <= high ? root.Val : 0;

        // Skip a whole subtree when every value in it is out of range.
        if (root.Val >= low) sum += RangeSumBST(root.Left, low, high);
        if (root.Val <= high) sum += RangeSumBST(root.Right, low, high);

        return sum;
    }

    public static int RangeSumBSTIterative(TreeNode root, int low, int high)
    {
        var sum = 0;
        Queue<TreeNode> queue = [];
        queue.Enqueue(root);

        while (queue.Count != 0)
        {
            var node = queue.Dequeue();

            if (node.Val >= low && node.Val <= high) sum += node.Val;
            if (node.Left != null && node.Val >= low) queue.Enqueue(node.Left);
            if (node.Right != null && node.Val <= high) queue.Enqueue(node.Right);
        }

        return sum;
    }

    // https://leetcode.com/problems/minimum-absolute-difference-in-bst/
    // An in-order walk lists BST values in sorted order, so the answer is the smallest gap between neighbours.
    public static int GetMinimumDifference(TreeNode root) => MinGap(Dfs.InOrder(root));

    public static int GetMinimumDifferenceIterative(TreeNode root) => MinGap(InOrderIterative(root));

    private static List<int> InOrderIterative(TreeNode root)
    {
        Stack<TreeNode> stack = [];
        List<int> values = [];
        TreeNode? current = root;

        while (stack.Count != 0 || current != null)
        {
            if (current != null)
            {
                stack.Push(current);
                current = current.Left;
            }
            else
            {
                current = stack.Pop();
                values.Add(current.Val);
                current = current.Right;
            }
        }

        return values;
    }

    private static int MinGap(List<int> sorted)
    {
        var result = int.MaxValue;

        for (var i = 1; i < sorted.Count; i++)
        {
            result = Math.Min(result, sorted[i] - sorted[i - 1]);
        }

        return result;
    }

    // https://leetcode.com/problems/validate-binary-search-tree/
    public static bool IsValidBST(TreeNode? root) => IsWithin(root, long.MinValue, long.MaxValue);

    // Every node must lie strictly between the bounds inherited from its ancestors.
    private static bool IsWithin(TreeNode? node, long low, long high)
    {
        if (node == null) return true;
        if (node.Val <= low || node.Val >= high) return false;

        return IsWithin(node.Left, low, node.Val) && IsWithin(node.Right, node.Val, high);
    }

    public static bool IsValidBSTIterative(TreeNode root)
    {
        Stack<(TreeNode Node, long Low, long High)> stack = [];
        stack.Push((root, long.MinValue, long.MaxValue));

        while (stack.Count != 0)
        {
            var (node, low, high) = stack.Pop();
            if (node.Val <= low || node.Val >= high) return false;

            if (node.Left != null) stack.Push((node.Left, low, node.Val));
            if (node.Right != null) stack.Push((node.Right, node.Val, high));
        }

        return true;
    }

    // https://leetcode.com/problems/insert-into-a-binary-search-tree/
    public static TreeNode InsertIntoBST(TreeNode? root, int val)
    {
        if (root == null) return new TreeNode(val);

        if (val <= root.Val) root.Left = InsertIntoBST(root.Left, val);
        else root.Right = InsertIntoBST(root.Right, val);

        return root;
    }

    // https://leetcode.com/problems/closest-binary-search-tree-value/
    public static int ClosestValue(TreeNode? root, double target)
    {
        if (root == null) return 0;

        const double epsilon = 1e-9;
        var result = root.Val;
        var minDistance = Math.Abs(target - result);

        // Walk down one path like a search; on a tie keep the smaller value.
        while (root != null)
        {
            var distance = Math.Abs(target - root.Val);

            if (distance < minDistance || (Math.Abs(distance - minDistance) < epsilon && root.Val < result))
            {
                minDistance = distance;
                result = root.Val;
            }

            root = target < root.Val ? root.Left : root.Right;
        }

        return result;
    }
}
