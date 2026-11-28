namespace DSA.LeetCode.TreesAndGraphs;

// Depth-first search on binary trees: go as deep as possible before backtracking.
// Recursive solutions use the call stack; the *Iterative variants use an explicit Stack of (node, state) tuples.
public static class Dfs
{
    // Pre-order: node, then left subtree, then right subtree.
    public static List<int> PreOrder(TreeNode? root)
    {
        List<int> values = [];
        Visit(root);
        return values;

        void Visit(TreeNode? node)
        {
            if (node == null) return;
            values.Add(node.Val);
            Visit(node.Left);
            Visit(node.Right);
        }
    }

    // In-order: left subtree, then node, then right subtree (sorted order for a BST).
    public static List<int> InOrder(TreeNode? root)
    {
        List<int> values = [];
        Visit(root);
        return values;

        void Visit(TreeNode? node)
        {
            if (node == null) return;
            Visit(node.Left);
            values.Add(node.Val);
            Visit(node.Right);
        }
    }

    // Post-order: left subtree, then right subtree, then node.
    public static List<int> PostOrder(TreeNode? root)
    {
        List<int> values = [];
        Visit(root);
        return values;

        void Visit(TreeNode? node)
        {
            if (node == null) return;
            Visit(node.Left);
            Visit(node.Right);
            values.Add(node.Val);
        }
    }

    // https://leetcode.com/problems/maximum-depth-of-binary-tree/
    public static int MaxDepth(TreeNode? root)
    {
        if (root == null) return 0;

        return 1 + Math.Max(MaxDepth(root.Left), MaxDepth(root.Right));
    }

    public static int MaxDepthIterative(TreeNode root)
    {
        Stack<(TreeNode Node, int Depth)> stack = [];
        stack.Push((root, 1));
        var maxDepth = 0;

        while (stack.Count != 0)
        {
            var (node, depth) = stack.Pop();
            maxDepth = Math.Max(maxDepth, depth);

            if (node.Right != null) stack.Push((node.Right, depth + 1));
            if (node.Left != null) stack.Push((node.Left, depth + 1));
        }

        return maxDepth;
    }

    // https://leetcode.com/problems/path-sum/
    public static bool HasPathSum(TreeNode? root, int targetSum)
    {
        if (root == null) return false;

        var remaining = targetSum - root.Val;
        if (root.Left == null && root.Right == null) return remaining == 0;

        return HasPathSum(root.Left, remaining) || HasPathSum(root.Right, remaining);
    }

    public static bool HasPathSumIterative(TreeNode root, int targetSum)
    {
        // Sum = the path sum from the root down to (and including) Node.
        Stack<(TreeNode Node, int Sum)> stack = [];
        stack.Push((root, root.Val));

        while (stack.Count != 0)
        {
            var (node, sum) = stack.Pop();
            if (node.Left == null && node.Right == null && sum == targetSum) return true;

            if (node.Left != null) stack.Push((node.Left, sum + node.Left.Val));
            if (node.Right != null) stack.Push((node.Right, sum + node.Right.Val));
        }

        return false;
    }

    // https://leetcode.com/problems/count-good-nodes-in-binary-tree/
    // A node is good when no node on the path from the root to it has a greater value.
    public static int GoodNodes(TreeNode root) => CountGoodNodes(root, int.MinValue);

    private static int CountGoodNodes(TreeNode? node, int maxSoFar)
    {
        if (node == null) return 0;

        var max = Math.Max(maxSoFar, node.Val);
        var good = node.Val >= maxSoFar ? 1 : 0;
        return good + CountGoodNodes(node.Left, max) + CountGoodNodes(node.Right, max);
    }

    public static int GoodNodesIterative(TreeNode root)
    {
        Stack<(TreeNode Node, int MaxSoFar)> stack = [];
        stack.Push((root, int.MinValue));
        var count = 0;

        while (stack.Count != 0)
        {
            var (node, maxSoFar) = stack.Pop();
            if (node.Val >= maxSoFar) count++;

            var max = Math.Max(maxSoFar, node.Val);
            if (node.Left != null) stack.Push((node.Left, max));
            if (node.Right != null) stack.Push((node.Right, max));
        }

        return count;
    }

    // https://leetcode.com/problems/same-tree/
    public static bool IsSameTree(TreeNode? p, TreeNode? q)
    {
        if (p == null && q == null) return true;
        if (p == null || q == null) return false;

        return p.Val == q.Val && IsSameTree(p.Left, q.Left) && IsSameTree(p.Right, q.Right);
    }

    // https://leetcode.com/problems/lowest-common-ancestor-of-a-binary-tree/
    public static TreeNode? LowestCommonAncestor(TreeNode? root, TreeNode p, TreeNode q)
    {
        if (root == null) return null;
        if (root == p || root == q) return root;

        var left = LowestCommonAncestor(root.Left, p, q);
        var right = LowestCommonAncestor(root.Right, p, q);

        // p and q were found on different sides, so root is where their paths split.
        if (left != null && right != null) return root;
        return left ?? right;
    }

    // https://leetcode.com/problems/minimum-depth-of-binary-tree/
    public static int MinDepth(TreeNode? root)
    {
        if (root == null) return 0;
        if (root.Left == null && root.Right == null) return 1;
        if (root.Right == null) return MinDepth(root.Left) + 1;
        if (root.Left == null) return MinDepth(root.Right) + 1;

        return Math.Min(MinDepth(root.Left), MinDepth(root.Right)) + 1;
    }

    // https://leetcode.com/problems/maximum-difference-between-node-and-ancestor/
    public static int MaxAncestorDiff(TreeNode root) => MaxAncestorDiff(root, root.Val, root.Val);

    private static int MaxAncestorDiff(TreeNode? node, int minAncestor, int maxAncestor)
    {
        if (node == null) return 0;

        var diff = Math.Max(Math.Abs(node.Val - minAncestor), Math.Abs(node.Val - maxAncestor));
        var min = Math.Min(minAncestor, node.Val);
        var max = Math.Max(maxAncestor, node.Val);

        return Math.Max(diff, Math.Max(MaxAncestorDiff(node.Left, min, max), MaxAncestorDiff(node.Right, min, max)));
    }

    // https://leetcode.com/problems/diameter-of-binary-tree/
    public static int DiameterOfBinaryTree(TreeNode? root)
    {
        var diameter = 0;
        Height(root);
        return diameter;

        // The longest path through a node is its left height + right height.
        int Height(TreeNode? node)
        {
            if (node == null) return 0;

            var left = Height(node.Left);
            var right = Height(node.Right);
            diameter = Math.Max(diameter, left + right);

            return 1 + Math.Max(left, right);
        }
    }

    // https://leetcode.com/problems/balanced-binary-tree/
    public static bool IsBalanced(TreeNode? root) => BalancedHeight(root) != -1;

    // Height of the subtree, or -1 as soon as any subtree turns out unbalanced.
    private static int BalancedHeight(TreeNode? node)
    {
        if (node is null) return 0;

        var left = BalancedHeight(node.Left);
        var right = BalancedHeight(node.Right);

        if (left == -1 || right == -1) return -1;
        if (Math.Abs(left - right) > 1) return -1;

        return 1 + Math.Max(left, right);
    }

    // https://leetcode.com/problems/construct-binary-tree-from-preorder-and-inorder-traversal/
    public static TreeNode? BuildTree(int[] preorder, int[] inorder)
    {
        // Preorder gives the root first; inorder tells where that root splits left/right.
        Dictionary<int, int> inorderIndexDict = [];
        var preorderIndex = 0;

        for (var i = 0; i < inorder.Length; i++)
        {
            inorderIndexDict.Add(inorder[i], i);
        }

        return BuildSubTree(0, inorder.Length - 1, preorder, inorderIndexDict, ref preorderIndex);
    }

    // left/right are bounds into inorder; preorderIndex is shared by ref so it keeps
    // advancing across the whole recursion instead of resetting on each return.
    private static TreeNode? BuildSubTree(int left, int right, int[] preorder, Dictionary<int, int> inorderIndexDict, ref int preorderIndex)
    {
        if (left > right) return null;

        var val = preorder[preorderIndex];
        var node = new TreeNode(val);

        preorderIndex++;

        var inorderIndex = inorderIndexDict[val];

        // Left subtree must be built first: preorder visits all of it before the right subtree.
        node.Left = BuildSubTree(left, inorderIndex - 1, preorder, inorderIndexDict, ref preorderIndex);
        node.Right = BuildSubTree(inorderIndex + 1, right, preorder, inorderIndexDict, ref preorderIndex);

        return node;
    }
}
