namespace DSA.LeetCode.TreesAndGraphs;

// Graph BFS: explore in rings of increasing distance, so the first time a node is reached is via a shortest path.
// Processing the queue one level at a time (levelSize = queue.Count) turns the level number into the distance.

// https://leetcode.com/problems/shortest-path-in-binary-matrix/
public class ShortestPathBinaryMatrixSolution
{
    private static readonly (int Row, int Col)[] Directions =
        [(-1, -1), (-1, 0), (-1, 1), (0, 1), (1, 1), (1, 0), (1, -1), (0, -1)];

    public int ShortestPathBinaryMatrix(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        if (grid[0][0] == 1 || grid[m - 1][n - 1] == 1) return -1;

        Queue<(int Row, int Col)> queue = [];
        HashSet<(int Row, int Col)> seen = [(0, 0)];
        queue.Enqueue((0, 0));
        var distance = 1; // the starting cell counts

        while (queue.Count != 0)
        {
            var levelSize = queue.Count;

            for (var i = 0; i < levelSize; i++)
            {
                var (row, col) = queue.Dequeue();
                if (row == m - 1 && col == n - 1) return distance;

                foreach (var (dRow, dCol) in Directions)
                {
                    var next = (Row: row + dRow, Col: col + dCol);
                    if (IsOpen(grid, next) && seen.Add(next)) queue.Enqueue(next);
                }
            }

            distance++;
        }

        return -1;
    }

    private static bool IsOpen(int[][] grid, (int Row, int Col) cell) =>
        cell.Row >= 0 && cell.Row < grid.Length && cell.Col >= 0 && cell.Col < grid[0].Length && grid[cell.Row][cell.Col] == 0;
}

// https://leetcode.com/problems/all-nodes-distance-k-in-binary-tree/
// Record every node's parent with a DFS, then the tree is an undirected graph: BFS k levels out from target.
public class AllNodesDistanceKInBinaryTree
{
    private readonly Dictionary<TreeNode, TreeNode> _parents = [];
    private readonly HashSet<TreeNode> _seen = [];

    public IList<int> DistanceK(TreeNode root, TreeNode target, int k)
    {
        RecordParents(root, null);

        Queue<TreeNode> queue = [];
        queue.Enqueue(target);
        _seen.Add(target);

        for (var distance = 0; distance < k && queue.Count != 0; distance++)
        {
            var levelSize = queue.Count;

            for (var i = 0; i < levelSize; i++)
            {
                var node = queue.Dequeue();
                TreeNode?[] neighbors = [node.Left, node.Right, _parents.GetValueOrDefault(node)];

                foreach (var neighbor in neighbors)
                {
                    if (neighbor != null && _seen.Add(neighbor)) queue.Enqueue(neighbor);
                }
            }
        }

        return [.. queue.Select(node => node.Val)];
    }

    private void RecordParents(TreeNode? node, TreeNode? parent)
    {
        if (node == null) return;
        if (parent != null) _parents.Add(node, parent);

        RecordParents(node.Left, node);
        RecordParents(node.Right, node);
    }
}

// https://leetcode.com/problems/01-matrix/
// Multi-source BFS: start from every 0 at once; the level at which a 1 is reached is its distance.
public class Matrix01
{
    private static readonly (int Row, int Col)[] Directions = [(-1, 0), (1, 0), (0, 1), (0, -1)];

    public int[][] UpdateMatrix(int[][] mat)
    {
        Queue<(int Row, int Col)> queue = [];
        HashSet<(int Row, int Col)> seen = [];

        for (var row = 0; row < mat.Length; row++)
        {
            for (var col = 0; col < mat[0].Length; col++)
            {
                if (mat[row][col] != 0) continue;
                queue.Enqueue((row, col));
                seen.Add((row, col));
            }
        }

        var distance = 0;
        while (queue.Count != 0)
        {
            var levelSize = queue.Count;
            distance++;

            for (var i = 0; i < levelSize; i++)
            {
                var (row, col) = queue.Dequeue();

                foreach (var (dRow, dCol) in Directions)
                {
                    var next = (Row: row + dRow, Col: col + dCol);
                    if (!IsOne(mat, next) || !seen.Add(next)) continue;

                    mat[next.Row][next.Col] = distance;
                    queue.Enqueue(next);
                }
            }
        }

        return mat;
    }

    private static bool IsOne(int[][] mat, (int Row, int Col) cell) =>
        cell.Row >= 0 && cell.Row < mat.Length && cell.Col >= 0 && cell.Col < mat[0].Length && mat[cell.Row][cell.Col] == 1;
}

// https://leetcode.com/problems/shortest-path-in-a-grid-with-obstacles-elimination/
// The BFS state is (row, col, eliminations left): reaching a cell with more eliminations left is a different state.
public class ShortestPathInAGridWithObstaclesElimination
{
    private static readonly (int Row, int Col)[] Directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    public int ShortestPath(int[][] grid, int k)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        HashSet<(int Row, int Col, int Remaining)> seen = [(0, 0, k)];
        Queue<(int Row, int Col, int Remaining, int Steps)> queue = [];
        queue.Enqueue((0, 0, k, 0));

        while (queue.Count != 0)
        {
            var (row, col, remaining, steps) = queue.Dequeue();
            if (row == m - 1 && col == n - 1) return steps;

            foreach (var (dRow, dCol) in Directions)
            {
                var nextRow = row + dRow;
                var nextCol = col + dCol;
                if (nextRow < 0 || nextRow >= m || nextCol < 0 || nextCol >= n) continue;

                var nextRemaining = grid[nextRow][nextCol] == 0 ? remaining : remaining - 1;
                if (nextRemaining < 0 || !seen.Add((nextRow, nextCol, nextRemaining))) continue;

                queue.Enqueue((nextRow, nextCol, nextRemaining, steps + 1));
            }
        }

        return -1;
    }
}

// https://leetcode.com/problems/shortest-path-with-alternating-colors/
// Every edge is red or blue, and a valid path never uses two edges of the same color in a row.
// BFS over (node, color the next edge must have) states: reaching a node right after a red edge allows
// different next steps than reaching it after a blue one, so both states are tracked separately.
//
// e.g. n = 3, red = [[0,1], [1,2]], blue = [[0,1]]:
//   0 -blue-> 1 -red-> 2 is valid (length 2) while 0 -red-> 1 -red-> 2 is not, so the answer is [0, 1, 2].
public class ShortestAlternatingPathsSolution
{
    private const int RED = 0;
    private const int BLUE = 1;

    public int[] ShortestAlternatingPaths(int n, int[][] redEdges, int[][] blueEdges)
    {
        // graph[color][node] = the nodes reachable from node through one edge of that color
        Dictionary<int, List<int>>[] graph = [BuildAdjacency(redEdges), BuildAdjacency(blueEdges)];

        var answer = new int[n];
        Array.Fill(answer, -1);

        // Node 0 may start with either color.
        Queue<(int Node, int Color, int Steps)> queue = [];
        HashSet<(int Node, int Color)> seen = [(0, RED), (0, BLUE)];
        queue.Enqueue((0, RED, 0));
        queue.Enqueue((0, BLUE, 0));

        while (queue.Count > 0)
        {
            var (node, color, steps) = queue.Dequeue();
            if (answer[node] == -1) answer[node] = steps; // BFS reaches every node first by a shortest path

            if (!graph[color].TryGetValue(node, out var neighbors)) continue;

            var nextColor = 1 - color; // colors must alternate
            foreach (var neighbor in neighbors)
            {
                if (seen.Add((neighbor, nextColor))) queue.Enqueue((neighbor, nextColor, steps + 1));
            }
        }

        return answer;
    }

    private static Dictionary<int, List<int>> BuildAdjacency(int[][] edges)
    {
        Dictionary<int, List<int>> adjacency = [];

        foreach (var edge in edges)
        {
            if (!adjacency.TryGetValue(edge[0], out var neighbors))
            {
                neighbors = [];
                adjacency[edge[0]] = neighbors;
            }

            neighbors.Add(edge[1]);
        }

        return adjacency;
    }
}

// https://leetcode.com/problems/nearest-exit-from-entrance-in-maze/
public class NearestExitFromEntranceInMaze
{
    private const char WALL = '+';
    private static readonly (int Row, int Col)[] Directions = [(0, 1), (1, 0), (-1, 0), (0, -1)];

    public int NearestExit(char[][] maze, int[] entrance)
    {
        var start = (Row: entrance[0], Col: entrance[1]);
        HashSet<(int Row, int Col)> seen = [start];
        Queue<(int Row, int Col, int Steps)> queue = [];
        queue.Enqueue((start.Row, start.Col, 0));

        while (queue.Count != 0)
        {
            var (row, col, steps) = queue.Dequeue();
            if ((row, col) != start && IsOnBorder(maze, row, col)) return steps;

            foreach (var (dRow, dCol) in Directions)
            {
                var next = (Row: row + dRow, Col: col + dCol);
                if (!IsOpen(maze, next) || !seen.Add(next)) continue;

                queue.Enqueue((next.Row, next.Col, steps + 1));
            }
        }

        return -1;
    }

    private static bool IsOpen(char[][] maze, (int Row, int Col) cell) =>
        cell.Row >= 0 && cell.Row < maze.Length && cell.Col >= 0 && cell.Col < maze[0].Length && maze[cell.Row][cell.Col] != WALL;

    private static bool IsOnBorder(char[][] maze, int row, int col) =>
        row == 0 || col == 0 || row == maze.Length - 1 || col == maze[0].Length - 1;
}

// https://leetcode.com/problems/snakes-and-ladders/
// The board is numbered from 1 to n^2 in a zigzag (boustrophedon) order, starting at the bottom-left:
// the bottom row goes left to right, the next row up right to left, and so on. For n = 6:
//   [36][35][34][33][32][31]
//   [25][26][27][28][29][30]
//   [24][23][22][21][20][19]
//   [13][14][15][16][17][18]
//   [12][11][10][09][08][07]
//   [01][02][03][04][05][06]
// BFS from square 1 finds the fewest dice rolls to reach n^2.
public class SnakesAndLaddersSolution
{
    public int SnakesAndLadders(int[][] board)
    {
        var n = board.Length;
        var target = n * n;

        Queue<(int Square, int Moves)> queue = [];
        HashSet<int> seen = [1];
        queue.Enqueue((1, 0));

        while (queue.Count > 0)
        {
            var (square, moves) = queue.Dequeue();

            for (var dice = 1; dice <= 6; dice++)
            {
                var next = square + dice;
                if (next > target) break;

                // Take the snake or ladder, if there is one.
                var (row, col) = GetPosition(next, n);
                if (board[row][col] != -1) next = board[row][col];

                if (next == target) return moves + 1;
                if (seen.Add(next)) queue.Enqueue((next, moves + 1));
            }
        }

        return -1;
    }

    // Converts a square number (1-based) to its (row, col) on the board, whose row 0 is the top row.
    private static (int Row, int Col) GetPosition(int square, int n)
    {
        var index = square - 1;
        var rowFromBottom = index / n;
        var row = n - 1 - rowFromBottom;

        // Even rows (counted from the bottom) run left to right, odd rows right to left.
        var col = rowFromBottom % 2 == 0 ? index % n : n - 1 - index % n;

        return (row, col);
    }
}
