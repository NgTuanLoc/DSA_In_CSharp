namespace DSA.DataStructure;

// Unbalanced binary search tree of unique ints: left subtree < node < right subtree.
public class BinarySearchTree
{
    private sealed class Node(int value)
    {
        public int Value { get; } = value;
        public Node? Left { get; set; }
        public Node? Right { get; set; }
    }

    private Node? _root;

    // Duplicates are ignored.
    public void Insert(int value)
    {
        if (_root == null)
        {
            _root = new Node(value);
            return;
        }

        var current = _root;
        while (true)
        {
            if (value == current.Value) return;

            if (value < current.Value)
            {
                if (current.Left == null)
                {
                    current.Left = new Node(value);
                    return;
                }
                current = current.Left;
            }
            else
            {
                if (current.Right == null)
                {
                    current.Right = new Node(value);
                    return;
                }
                current = current.Right;
            }
        }
    }

    public bool Find(int value)
    {
        var current = _root;
        while (current != null)
        {
            if (value == current.Value) return true;
            current = value < current.Value ? current.Left : current.Right;
        }

        return false;
    }

    // Level by level, left to right.
    public List<int> Bfs()
    {
        List<int> values = [];
        if (_root == null) return values;

        Queue<Node> queue = new();
        queue.Enqueue(_root);

        while (queue.Count != 0)
        {
            var node = queue.Dequeue();
            values.Add(node.Value);
            if (node.Left != null) queue.Enqueue(node.Left);
            if (node.Right != null) queue.Enqueue(node.Right);
        }

        return values;
    }

    // Node, then left subtree, then right subtree.
    public List<int> DfsPreOrder()
    {
        List<int> values = [];
        PreOrder(_root, values);
        return values;
    }

    // Left subtree, then right subtree, then node.
    public List<int> DfsPostOrder()
    {
        List<int> values = [];
        PostOrder(_root, values);
        return values;
    }

    // Left subtree, then node, then right subtree: yields the values in sorted order.
    public List<int> DfsInOrder()
    {
        List<int> values = [];
        InOrder(_root, values);
        return values;
    }

    private static void PreOrder(Node? node, List<int> values)
    {
        if (node == null) return;
        values.Add(node.Value);
        PreOrder(node.Left, values);
        PreOrder(node.Right, values);
    }

    private static void PostOrder(Node? node, List<int> values)
    {
        if (node == null) return;
        PostOrder(node.Left, values);
        PostOrder(node.Right, values);
        values.Add(node.Value);
    }

    private static void InOrder(Node? node, List<int> values)
    {
        if (node == null) return;
        InOrder(node.Left, values);
        values.Add(node.Value);
        InOrder(node.Right, values);
    }
}
