namespace DSA.LeetCode.TreesAndGraphs;

// Breadth-first search on binary trees: visit nodes level by level with a queue.
// Reading queue.Count at the start of a level tells how many nodes belong to that level.
public static class Bfs
{
    // The BFS template: every node's value in level order.
    public static List<int> LevelOrder(TreeNode? root)
    {
        List<int> values = [];
        if (root == null) return values;

        Queue<TreeNode> queue = [];
        queue.Enqueue(root);

        while (queue.Count != 0)
        {
            var node = queue.Dequeue();
            values.Add(node.Val);

            if (node.Left != null) queue.Enqueue(node.Left);
            if (node.Right != null) queue.Enqueue(node.Right);
        }

        return values;
    }

    public static IList<int> RightSideView(TreeNode? root)
    {
        // https://leetcode.com/problems/binary-tree-right-side-view/
        if (root is null) return [];

        List<int> result = [];
        Queue<TreeNode> queue = [];
        queue.Enqueue(root);

        while (queue.Count != 0)
        {
            var levelSize = queue.Count;

            for (var i = 0; i < levelSize; i++)
            {
                var node = queue.Dequeue();

                if (node.Left != null) queue.Enqueue(node.Left);
                if (node.Right != null) queue.Enqueue(node.Right);

                if (i == levelSize - 1) result.Add(node.Val);
            }
        }

        return result;
    }

    public static IList<int> LargestValues(TreeNode? root)
    {
        // https://leetcode.com/problems/find-largest-value-in-each-tree-row/
        List<int> result = [];
        if (root == null) return result;

        Queue<TreeNode> queue = [];
        queue.Enqueue(root);

        while (queue.Count != 0)
        {
            var levelSize = queue.Count;
            var max = int.MinValue;

            for (var i = 0; i < levelSize; i++)
            {
                var node = queue.Dequeue();
                max = Math.Max(max, node.Val);

                if (node.Left != null) queue.Enqueue(node.Left);
                if (node.Right != null) queue.Enqueue(node.Right);
            }

            result.Add(max);
        }

        return result;
    }

    public static int DeepestLeavesSum(TreeNode? root)
    {
        // https://leetcode.com/problems/deepest-leaves-sum/
        if (root == null) return 0;

        Queue<TreeNode> queue = [];
        queue.Enqueue(root);
        var levelSum = 0;

        while (queue.Count != 0)
        {
            var levelSize = queue.Count;
            levelSum = 0; // after the last level this holds the deepest leaves' sum

            for (var i = 0; i < levelSize; i++)
            {
                var node = queue.Dequeue();
                levelSum += node.Val;

                if (node.Left != null) queue.Enqueue(node.Left);
                if (node.Right != null) queue.Enqueue(node.Right);
            }
        }

        return levelSum;
    }

    public static IList<IList<int>> ZigzagLevelOrder(TreeNode? root)
    {
        // https://leetcode.com/problems/binary-tree-zigzag-level-order-traversal/
        List<IList<int>> result = [];
        if (root == null) return result;

        Queue<TreeNode> queue = [];
        queue.Enqueue(root);
        var rightToLeft = false;

        while (queue.Count != 0)
        {
            var levelSize = queue.Count;
            List<int> level = [];

            for (var i = 0; i < levelSize; i++)
            {
                var node = queue.Dequeue();
                level.Add(node.Val);

                if (node.Left != null) queue.Enqueue(node.Left);
                if (node.Right != null) queue.Enqueue(node.Right);
            }

            if (rightToLeft) level.Reverse();

            result.Add(level);
            rightToLeft = !rightToLeft;
        }

        return result;
    }

    public static int WidthOfBinaryTree(TreeNode? root)
    {
        // https://leetcode.com/problems/maximum-width-of-binary-tree/
        // Number the nodes like a heap (children of i are 2i and 2i + 1); a level's width is last - first + 1.
        if (root is null) return 0;

        Queue<(int Index, TreeNode Node)> queue = [];
        queue.Enqueue((0, root));
        var max = 1;

        while (queue.Count != 0)
        {
            var levelSize = queue.Count;

            for (var i = 0; i < levelSize; i++)
            {
                var (index, node) = queue.Dequeue();
                if (node.Left != null) queue.Enqueue((index * 2, node.Left));
                if (node.Right != null) queue.Enqueue((index * 2 + 1, node.Right));
            }

            if (queue.Count <= 1) continue;

            var first = queue.Peek().Index;
            var last = queue.Last().Index;
            max = Math.Max(max, last - first + 1);
        }

        return max;
    }
}
