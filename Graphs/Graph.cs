namespace DSA.CSharp.Graphs;

public class Graph
{
    private readonly Dictionary<int, List<int>> adjacencyList = new();

    // Add vertex
    public void AddVertex(int vertex)
    {
        if (!adjacencyList.ContainsKey(vertex))
            adjacencyList[vertex] = new List<int>();
    }

    // Add edge (undirected)
    public void AddEdge(int v1, int v2)
    {
        AddVertex(v1);
        AddVertex(v2);

        adjacencyList[v1].Add(v2);
        adjacencyList[v2].Add(v1);
    }

    // BFS traversal
    public List<int> BFS(int start)
    {
        Queue<int> queue = new();
        HashSet<int> visited = new();
        List<int> result = new();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            int vertex = queue.Dequeue();
            result.Add(vertex);

            foreach (int neighbor in adjacencyList[vertex])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }

        return result;
    }

    // DFS traversal
    public List<int> DFS(int start)
    {
        HashSet<int> visited = new();
        List<int> result = new();

        DFSRecursive(start, visited, result);
        return result;
    }

    private void DFSRecursive(int vertex, HashSet<int> visited, List<int> result)
    {
        visited.Add(vertex);
        result.Add(vertex);

        foreach (int neighbor in adjacencyList[vertex])
        {
            if (!visited.Contains(neighbor))
                DFSRecursive(neighbor, visited, result);
        }
    }
}