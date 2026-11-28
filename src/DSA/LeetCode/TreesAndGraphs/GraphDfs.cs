namespace DSA.LeetCode.TreesAndGraphs;

// Graph DFS. Each solution keeps a recursive Dfs next to an iterative DfsIterative (explicit stack);
// both visit the same nodes, so either can be called. A HashSet "seen" stops the search from revisiting nodes.
// Like LeetCode's Solution classes, these keep state in fields: use a new instance for every input.

// https://leetcode.com/problems/number-of-provinces/
public class NumberOfProvinces
{
    private readonly Dictionary<int, List<int>> _graph = [];
    private readonly HashSet<int> _seen = [];

    public int FindCircleNum(int[][] isConnected)
    {
        var n = isConnected.Length;
        for (var i = 0; i < n; i++)
        {
            _graph[i] = [];
        }

        for (var i = 0; i < n; i++)
        {
            for (var j = i + 1; j < n; j++)
            {
                if (isConnected[i][j] != 1) continue;
                _graph[i].Add(j);
                _graph[j].Add(i);
            }
        }

        var provinces = 0;
        for (var i = 0; i < n; i++)
        {
            if (!_seen.Add(i)) continue;
            provinces++;
            DfsIterative(i);
        }

        return provinces;
    }

    private void Dfs(int node)
    {
        foreach (var neighbor in _graph[node])
        {
            if (_seen.Add(neighbor)) Dfs(neighbor);
        }
    }

    private void DfsIterative(int start)
    {
        Stack<int> stack = [];
        stack.Push(start);

        while (stack.Count != 0)
        {
            foreach (var neighbor in _graph[stack.Pop()])
            {
                if (_seen.Add(neighbor)) stack.Push(neighbor);
            }
        }
    }
}

// https://leetcode.com/problems/number-of-islands/
public class NumberOfIslands
{
    private static readonly (int Row, int Col)[] Directions = [(0, 1), (1, 0), (0, -1), (-1, 0)];
    private readonly HashSet<(int Row, int Col)> _seen = [];
    private char[][] _grid = [];

    public int NumIslands(char[][] grid)
    {
        _grid = grid;
        _seen.Clear();
        var islands = 0;

        for (var row = 0; row < grid.Length; row++)
        {
            for (var col = 0; col < grid[0].Length; col++)
            {
                if (grid[row][col] != '1' || !_seen.Add((row, col))) continue;
                islands++;
                DfsIterative(row, col);
            }
        }

        return islands;
    }

    private void Dfs(int row, int col)
    {
        foreach (var (dRow, dCol) in Directions)
        {
            var next = (Row: row + dRow, Col: col + dCol);
            if (IsLand(next) && _seen.Add(next)) Dfs(next.Row, next.Col);
        }
    }

    private void DfsIterative(int row, int col)
    {
        Stack<(int Row, int Col)> stack = [];
        stack.Push((row, col));

        while (stack.Count != 0)
        {
            var (currentRow, currentCol) = stack.Pop();

            foreach (var (dRow, dCol) in Directions)
            {
                var next = (currentRow + dRow, currentCol + dCol);
                if (IsLand(next) && _seen.Add(next)) stack.Push(next);
            }
        }
    }

    private bool IsLand((int Row, int Col) cell) =>
        cell.Row >= 0 && cell.Row < _grid.Length && cell.Col >= 0 && cell.Col < _grid[0].Length && _grid[cell.Row][cell.Col] == '1';
}

// https://leetcode.com/problems/reorder-routes-to-make-all-paths-lead-to-the-city-zero/
// Walk out from city 0 treating roads as undirected; every road that points away from 0 has to be reversed.
public class MinReorderToTheCityZero
{
    private readonly Dictionary<int, List<int>> _graph = [];
    private readonly HashSet<int> _seen = [];
    private readonly HashSet<(int From, int To)> _roads = [];
    private int _result;

    public int MinReorder(int n, int[][] connections)
    {
        for (var i = 0; i < n; i++)
        {
            _graph[i] = [];
        }

        foreach (var connection in connections)
        {
            _graph[connection[0]].Add(connection[1]);
            _graph[connection[1]].Add(connection[0]);
            _roads.Add((connection[0], connection[1]));
        }

        _seen.Add(0);
        DfsIterative(0);

        return _result;
    }

    private void Dfs(int node)
    {
        foreach (var neighbor in _graph[node])
        {
            if (!_seen.Add(neighbor)) continue;
            if (_roads.Contains((node, neighbor))) _result++;
            Dfs(neighbor);
        }
    }

    private void DfsIterative(int start)
    {
        Stack<int> stack = [];
        stack.Push(start);

        while (stack.Count != 0)
        {
            var node = stack.Pop();

            foreach (var neighbor in _graph[node])
            {
                if (!_seen.Add(neighbor)) continue;
                if (_roads.Contains((node, neighbor))) _result++;
                stack.Push(neighbor);
            }
        }
    }
}

// https://leetcode.com/problems/keys-and-rooms/
public class KeysAndRooms
{
    private readonly HashSet<int> _seen = [];

    public bool CanVisitAllRooms(IList<IList<int>> rooms)
    {
        _seen.Add(0);
        DfsIterative(0, rooms);

        return rooms.Count == _seen.Count;
    }

    private void Dfs(int room, IList<IList<int>> rooms)
    {
        foreach (var key in rooms[room])
        {
            if (_seen.Add(key)) Dfs(key, rooms);
        }
    }

    private void DfsIterative(int start, IList<IList<int>> rooms)
    {
        Stack<int> stack = [];
        stack.Push(start);

        while (stack.Count != 0)
        {
            foreach (var key in rooms[stack.Pop()])
            {
                if (_seen.Add(key)) stack.Push(key);
            }
        }
    }
}

// https://leetcode.com/problems/minimum-number-of-vertices-to-reach-all-nodes/
// Every node with an incoming edge is reachable from somewhere else, so the answer is the nodes without one.
public class MinimumNumberOfVerticesToReachAllNodes
{
    private readonly HashSet<int> _result = [];
    private readonly HashSet<int> _hasIncomingEdge = [];
    private readonly Dictionary<int, List<int>> _graph = [];
    private readonly HashSet<int> _seen = [];
    private readonly HashSet<(int From, int To)> _edges = [];

    public IList<int> FindSmallestSetOfVertices(int n, IList<IList<int>> edges)
    {
        for (var i = 0; i < n; i++)
        {
            _graph[i] = [];
        }

        foreach (var edge in edges)
        {
            _graph[edge[0]].Add(edge[1]);
            _graph[edge[1]].Add(edge[0]);
            _edges.Add((edge[0], edge[1]));
        }

        for (var i = 0; i < n; i++)
        {
            if (_graph[i].Count == 0) _result.Add(i); // an isolated node can only be reached from itself
            if (!_seen.Contains(i)) DfsIterative(i);
        }

        _result.ExceptWith(_hasIncomingEdge);
        return [.. _result];
    }

    private void Dfs(int node)
    {
        foreach (var neighbor in _graph[node])
        {
            RecordEdge(node, neighbor);
            if (_seen.Add(neighbor)) Dfs(neighbor);
        }
    }

    private void DfsIterative(int start)
    {
        Stack<int> stack = [];
        stack.Push(start);

        while (stack.Count != 0)
        {
            var node = stack.Pop();

            foreach (var neighbor in _graph[node])
            {
                RecordEdge(node, neighbor);
                if (_seen.Add(neighbor)) stack.Push(neighbor);
            }
        }
    }

    // Walking node -> neighbor along a real (directed) edge means node has an outgoing edge and neighbor an incoming one.
    private void RecordEdge(int node, int neighbor)
    {
        if (!_edges.Contains((node, neighbor))) return;
        _result.Add(node);
        _hasIncomingEdge.Add(neighbor);
    }

    public static IList<int> FindSmallestSetOfVerticesWithInDegreeApproach(int n, IList<IList<int>> edges)
    {
        HashSet<int> answer = [.. Enumerable.Range(0, n)];

        foreach (var edge in edges)
        {
            answer.Remove(edge[1]);
        }

        return [.. answer];
    }
}

// https://leetcode.com/problems/find-if-path-exists-in-graph/
public class FindIfPathExistsInGraph
{
    private readonly Dictionary<int, List<int>> _graph = [];
    private readonly HashSet<int> _seen = [];

    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        for (var i = 0; i < n; i++)
        {
            _graph[i] = [];
        }

        foreach (var edge in edges)
        {
            _graph[edge[0]].Add(edge[1]);
            _graph[edge[1]].Add(edge[0]);
        }

        _seen.Add(source);
        DfsIterative(source);

        return _seen.Contains(destination);
    }

    private void Dfs(int node)
    {
        foreach (var neighbor in _graph[node])
        {
            if (_seen.Add(neighbor)) Dfs(neighbor);
        }
    }

    private void DfsIterative(int start)
    {
        Stack<int> stack = [];
        stack.Push(start);

        while (stack.Count != 0)
        {
            foreach (var neighbor in _graph[stack.Pop()])
            {
                if (_seen.Add(neighbor)) stack.Push(neighbor);
            }
        }
    }
}

// https://leetcode.com/problems/number-of-connected-components-in-an-undirected-graph/
public class ConnectedComponentsInUndirectedGraph
{
    private readonly Dictionary<int, List<int>> _graph = [];
    private readonly HashSet<int> _seen = [];

    public int CountComponents(int n, int[][] edges)
    {
        for (var i = 0; i < n; i++)
        {
            _graph[i] = [];
        }

        foreach (var edge in edges)
        {
            _graph[edge[0]].Add(edge[1]);
            _graph[edge[1]].Add(edge[0]);
        }

        var components = 0;
        for (var i = 0; i < n; i++)
        {
            if (!_seen.Add(i)) continue;
            components++;
            DfsIterative(i);
        }

        return components;
    }

    private void Dfs(int node)
    {
        foreach (var neighbor in _graph[node])
        {
            if (_seen.Add(neighbor)) Dfs(neighbor);
        }
    }

    private void DfsIterative(int start)
    {
        Stack<int> stack = [];
        stack.Push(start);

        while (stack.Count != 0)
        {
            foreach (var neighbor in _graph[stack.Pop()])
            {
                if (_seen.Add(neighbor)) stack.Push(neighbor);
            }
        }
    }
}

// https://leetcode.com/problems/max-area-of-island/
public class MaxAreaOfIslandSolution
{
    private readonly HashSet<(int Row, int Col)> _seen = [];

    public int MaxAreaOfIsland(int[][] grid)
    {
        var maxArea = 0;

        for (var row = 0; row < grid.Length; row++)
        {
            for (var col = 0; col < grid[0].Length; col++)
            {
                maxArea = Math.Max(maxArea, Dfs(grid, row, col));
            }
        }

        return maxArea;
    }

    // Size of the not-yet-visited island that contains (row, col); 0 for water or an already counted cell.
    private int Dfs(int[][] grid, int row, int col)
    {
        var isLand = row >= 0 && row < grid.Length && col >= 0 && col < grid[0].Length && grid[row][col] == 1;
        if (!isLand || !_seen.Add((row, col))) return 0;

        return 1 + Dfs(grid, row + 1, col) + Dfs(grid, row - 1, col) + Dfs(grid, row, col + 1) + Dfs(grid, row, col - 1);
    }
}

// https://leetcode.com/problems/reachable-nodes-with-restrictions/
public class ReachableNodesWithRestrictions
{
    private readonly Dictionary<int, List<int>> _graph = [];
    private readonly HashSet<int> _seen = [];
    private int _result;

    public int ReachableNodes(int n, int[][] edges, int[] restricted)
    {
        for (var i = 0; i < n; i++)
        {
            _graph[i] = [];
        }

        foreach (var edge in edges)
        {
            _graph[edge[0]].Add(edge[1]);
            _graph[edge[1]].Add(edge[0]);
        }

        // Treating restricted nodes as already seen keeps the search from ever entering them.
        _seen.UnionWith(restricted);
        if (!_seen.Add(0)) return 0;

        _result = 1; // node 0 itself
        Dfs(0);

        return _result;
    }

    private void Dfs(int node)
    {
        foreach (var neighbor in _graph[node])
        {
            if (!_seen.Add(neighbor)) continue;
            _result++;
            Dfs(neighbor);
        }
    }

    private void DfsIterative(int start)
    {
        Stack<int> stack = [];
        stack.Push(start);

        while (stack.Count != 0)
        {
            foreach (var neighbor in _graph[stack.Pop()])
            {
                if (!_seen.Add(neighbor)) continue;
                _result++;
                stack.Push(neighbor);
            }
        }
    }
}
