namespace DSA.CSharp.Graphs;

public class WeightedGraph
{
    private readonly Dictionary<int, List<(int neighbor, int weight)>> adjacencyList = new();

    public void AddVertex(int vertex)
    {
        if (!adjacencyList.ContainsKey(vertex))
            adjacencyList[vertex] = new();
    }

    public void AddEdge(int v1, int v2, int weight)
    {
        AddVertex(v1);
        AddVertex(v2);

        adjacencyList[v1].Add((v2, weight));
        adjacencyList[v2].Add((v1, weight));
    }

    public Dictionary<int, int> Dijkstra(int start)
    {
        var distances = new Dictionary<int, int>();
        var pq = new PriorityQueue<int, int>();

        foreach (var vertex in adjacencyList.Keys)
            distances[vertex] = int.MaxValue;

        distances[start] = 0;
        pq.Enqueue(start, 0);

        while (pq.Count > 0)
        {
            int current = pq.Dequeue();

            foreach (var (neighbor, weight) in adjacencyList[current])
            {
                int newDist = distances[current] + weight;

                if (newDist < distances[neighbor])
                {
                    distances[neighbor] = newDist;
                    pq.Enqueue(neighbor, newDist);
                }
            }
        }

        return distances;
    }
}