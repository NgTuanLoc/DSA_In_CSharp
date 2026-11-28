using static DSA.Utils;

namespace DSA.LeetCode.TreesAndGraphs;

public static class TreesAndGraphsExample
{
    public static void RunDfs()
    {
        //         0
        //       /   \
        //      1     2
        //     / \     \
        //    3   4     5
        //         \
        //          6
        var root = BuildBinaryTree([0, 1, 2, 3, 4, null, 5, null, null, null, 6])!;

        Header("Tree traversals");
        Print(root);
        Print(Dfs.PreOrder(root));
        Print(Dfs.InOrder(root));
        Print(Dfs.PostOrder(root));

        Header("Tree DFS");
        Print(Dfs.MaxDepth(root));
        Print(Dfs.MaxDepthIterative(root));
        Print(Dfs.HasPathSum(root, 4));
        Print(Dfs.HasPathSumIterative(root, 4));
        Print(Dfs.GoodNodes(root));
        Print(Dfs.GoodNodesIterative(root));
        Print(Dfs.IsSameTree(BuildBinaryTree([1, 2, 3]), BuildBinaryTree([1, 2, 3])));
        Print(Dfs.IsSameTree(BuildBinaryTree([1, 2]), BuildBinaryTree([1, null, 2])));

        var family = BuildBinaryTree([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4])!;
        Print(Dfs.LowestCommonAncestor(family, FindTreeNode(family, 5)!, FindTreeNode(family, 1)!)?.Val);
        Print(Dfs.LowestCommonAncestor(family, FindTreeNode(family, 5)!, FindTreeNode(family, 4)!)?.Val);

        Print(Dfs.MinDepth(BuildBinaryTree([3, 9, 20, null, null, 15, 7])));
        Print(Dfs.MinDepth(BuildBinaryTree([2, null, 3, null, 4, null, 5, null, 6])));
        Print(Dfs.MaxAncestorDiff(BuildBinaryTree([8, 3, 10, 1, 6, null, 14, null, null, 4, 7, 13])!));
        Print(Dfs.DiameterOfBinaryTree(BuildBinaryTree([1, 2, 3, 4, 5])));
        Print(Dfs.IsBalanced(BuildBinaryTree([3, 9, 20, null, null, 15, 7])));
        Print(Dfs.IsBalanced(BuildBinaryTree([1, 2, 2, 3, 3, null, null, 4, 4])));
        Print(Dfs.BuildTree([3, 9, 20, 15, 7], [9, 3, 15, 20, 7]));
        Print(Dfs.BuildTree([-1], [-1]));
    }

    public static void RunBfs()
    {
        //          0
        //        /   \
        //       1     2
        //      / \     \
        //     3   4     5
        //    /   / \
        //   6   7   8
        var root = BuildBinaryTree([0, 1, 2, 3, 4, null, 5, 6, null, 7, 8])!;

        Header("Tree BFS");
        Print(Bfs.LevelOrder(root));
        Print(Bfs.RightSideView(BuildBinaryTree([1, 2, 3, null, 5, null, 4])));
        Print(Bfs.RightSideView(BuildBinaryTree([1, 2, 3, 4, null, null, null, 5])));
        Print(Bfs.LargestValues(root));
        Print(Bfs.DeepestLeavesSum(root));
        Print(Bfs.ZigzagLevelOrder(root));
        Print(Bfs.WidthOfBinaryTree(BuildBinaryTree([1, 3, 2, 5, 3, null, 9])));
        Print(Bfs.WidthOfBinaryTree(BuildBinaryTree([1, 3, 2, 5, null, null, 9, 6, null, 7])));
        Print(Bfs.WidthOfBinaryTree(BuildBinaryTree([1, 3, 2, 5])));
    }

    public static void RunBinarySearchTree()
    {
        var root = BuildBinarySearchTree([10, 5, 15, 3, 7, 18])!;

        Header("Binary search trees");
        Print(root);
        Print(BinarySearchTree.RangeSumBST(root, 7, 15));
        Print(BinarySearchTree.RangeSumBSTIterative(root, 7, 15));
        Print(BinarySearchTree.GetMinimumDifference(root));
        Print(BinarySearchTree.GetMinimumDifferenceIterative(root));
        Print(BinarySearchTree.IsValidBST(root));
        Print(BinarySearchTree.IsValidBSTIterative(root));
        Print(BinarySearchTree.IsValidBST(BuildBinaryTree([5, 1, 4, null, null, 3, 6])));
        Print(BinarySearchTree.InsertIntoBST(root, 6));
        Print(BinarySearchTree.ClosestValue(BuildBinaryTree([4, 2, 5, 1, 3]), 3.714286));
        Print(BinarySearchTree.ClosestValue(BuildBinaryTree([1, null, 2]), 3.428571));
    }

    public static void RunGraphDfs()
    {
        Header("Graph DFS");
        Print(new NumberOfProvinces().FindCircleNum([[1, 1, 0], [1, 1, 0], [0, 0, 1]]));
        Print(new NumberOfProvinces().FindCircleNum([[1, 0, 0], [0, 1, 0], [0, 0, 1]]));

        char[][] islands =
        [
            ['1', '1', '0', '0', '0'],
            ['1', '1', '0', '0', '0'],
            ['0', '0', '1', '0', '0'],
            ['0', '0', '0', '1', '1'],
        ];
        Print(new NumberOfIslands().NumIslands(islands));

        Print(new MinReorderToTheCityZero().MinReorder(6, [[0, 1], [1, 3], [2, 3], [4, 0], [4, 5]]));
        Print(new MinReorderToTheCityZero().MinReorder(5, [[1, 0], [1, 2], [3, 2], [3, 4]]));
        Print(new KeysAndRooms().CanVisitAllRooms([[1], [2], [3], []]));
        Print(new KeysAndRooms().CanVisitAllRooms([[1, 3], [3, 0, 1], [2], [0]]));
        Print(new MinimumNumberOfVerticesToReachAllNodes().FindSmallestSetOfVertices(6, [[0, 1], [0, 2], [2, 5], [3, 4], [4, 2]]));
        Print(MinimumNumberOfVerticesToReachAllNodes.FindSmallestSetOfVerticesWithInDegreeApproach(5, [[0, 1], [2, 1], [3, 1], [1, 4], [2, 4]]));
        Print(new FindIfPathExistsInGraph().ValidPath(3, [[0, 1], [1, 2], [2, 0]], 0, 2));
        Print(new FindIfPathExistsInGraph().ValidPath(6, [[0, 1], [0, 2], [3, 5], [5, 4], [4, 3]], 0, 5));
        Print(new ConnectedComponentsInUndirectedGraph().CountComponents(5, [[0, 1], [1, 2], [3, 4]]));
        Print(new ConnectedComponentsInUndirectedGraph().CountComponents(5, [[0, 1], [1, 2], [2, 3], [3, 4]]));

        int[][] island =
        [
            [0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0],
            [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0],
            [0, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0],
            [0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1, 0, 0],
            [0, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 0],
            [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0],
            [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0],
            [0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0],
        ];
        Print(new MaxAreaOfIslandSolution().MaxAreaOfIsland(island));

        Print(new ReachableNodesWithRestrictions().ReachableNodes(7, [[0, 1], [1, 2], [3, 1], [4, 0], [0, 5], [5, 6]], [4, 5]));
        Print(new ReachableNodesWithRestrictions().ReachableNodes(7, [[0, 1], [0, 2], [0, 5], [0, 4], [3, 2], [6, 5]], [4, 2, 1]));
    }

    public static void RunGraphBfs()
    {
        Header("Graph BFS");
        Print(new ShortestPathBinaryMatrixSolution().ShortestPathBinaryMatrix([[0, 1], [1, 0]]));
        Print(new ShortestPathBinaryMatrixSolution().ShortestPathBinaryMatrix([[0, 0, 0], [1, 1, 0], [1, 1, 0]]));
        Print(new ShortestPathBinaryMatrixSolution().ShortestPathBinaryMatrix([[1, 0, 0], [1, 1, 0], [1, 1, 0]]));

        var tree = BuildBinaryTree([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4])!;
        Print(new AllNodesDistanceKInBinaryTree().DistanceK(tree, FindTreeNode(tree, 5)!, 2));

        Print(new Matrix01().UpdateMatrix([[0, 0, 0], [0, 1, 0], [0, 0, 0]]));
        Print(new Matrix01().UpdateMatrix([[0, 0, 0], [0, 1, 0], [1, 1, 1]]));
        Print(new ShortestPathInAGridWithObstaclesElimination().ShortestPath([[0, 0, 0], [1, 1, 0], [0, 0, 0], [0, 1, 1], [0, 0, 0]], 1));
        Print(new ShortestPathInAGridWithObstaclesElimination().ShortestPath([[0, 1, 1], [1, 1, 1], [1, 0, 0]], 1));
        Print(new ShortestAlternatingPathsSolution().ShortestAlternatingPaths(3, [[0, 1], [1, 2]], []));
        Print(new ShortestAlternatingPathsSolution().ShortestAlternatingPaths(3, [[0, 1]], [[2, 1]]));
        Print(new NearestExitFromEntranceInMaze().NearestExit([['+', '+', '.', '+'], ['.', '.', '.', '+'], ['+', '+', '+', '.']], [1, 2]));
        Print(new NearestExitFromEntranceInMaze().NearestExit([['+', '+', '+'], ['.', '.', '.'], ['+', '+', '+']], [1, 0]));
        Print(new NearestExitFromEntranceInMaze().NearestExit([['.', '+']], [0, 0]));

        int[][] board =
        [
            [-1, -1, -1, -1, -1, -1],
            [-1, -1, -1, -1, -1, -1],
            [-1, -1, -1, -1, -1, -1],
            [-1, 35, -1, -1, 13, -1],
            [-1, -1, -1, -1, -1, -1],
            [-1, 15, -1, -1, -1, -1],
        ];
        Print(new SnakesAndLaddersSolution().SnakesAndLadders(board));
        Print(new SnakesAndLaddersSolution().SnakesAndLadders([[-1, -1], [-1, 3]]));
    }
}
