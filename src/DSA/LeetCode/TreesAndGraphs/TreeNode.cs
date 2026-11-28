namespace DSA.LeetCode.TreesAndGraphs;

public class TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
{
    public int Val { get; } = val;
    public TreeNode? Left { get; set; } = left;
    public TreeNode? Right { get; set; } = right;
}
