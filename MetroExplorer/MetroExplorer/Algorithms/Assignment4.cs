
namespace Arbeidskrav_1__Modul_1_Algoritmer;

public partial class TransportGraph
{
    
    
    private readonly Dictionary<string, List<string>> adjacencyList = new();

    public void AddStation(string station)
    {
        if (!adjacencyList.ContainsKey(station))
        {
            adjacencyList[station] = new List<string>();
        }
    }

    public void AddConnection(string stationA, string stationB)
    {
        AddStation(stationA);
        AddStation(stationB);

        if (!adjacencyList[stationA].Contains(stationB))
        {
            adjacencyList[stationA].Add(stationB);
        }

        if (!adjacencyList[stationB].Contains(stationA))
        {
            adjacencyList[stationB].Add(stationA);
        }
    }
    public List<string> Bfs(string startStation)
    {
        List<string> visitOrder = new List<string>();

        if (!adjacencyList.ContainsKey(startStation))
        {
            return visitOrder;
        }

        Queue<string> queue = new Queue<string>();
        HashSet<string> visited = new HashSet<string>();

        queue.Enqueue(startStation);
        visited.Add(startStation);

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();

            visitOrder.Add(current);

            foreach (string neighbor in adjacencyList[current])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }

        return visitOrder;
    }

    public int ShortestStops(string startStation, string targetStation)
    {
        if (!adjacencyList.ContainsKey(startStation) ||
            !adjacencyList.ContainsKey(targetStation))
        {
            return -1;
        }

        Queue<string> queue = new Queue<string>();
        HashSet<string> visited = new HashSet<string>();
        Dictionary<string, int> distance = new Dictionary<string, int>();

        queue.Enqueue(startStation);
        visited.Add(startStation);
        distance[startStation] = 0;

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();

            if (current == targetStation)
            {
                return distance[current];
            }

            foreach (string neighbor in adjacencyList[current])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);

                    distance[neighbor] = distance[current] + 1;

                    queue.Enqueue(neighbor);
                }
            }
        }

        return -1;
    }
}

public static class Assignment4
{
    public static void Run()
    {
        Console.WriteLine("============================");
        Console.WriteLine("Assignment 4: Graph and BFS");
        Console.WriteLine("============================");

        
        TransportGraph graph = TransportRoutes.BuildGraph();

        RunBfsTest(graph);

        Console.WriteLine("\nShortest stops tests:");

        RunDistanceTest(graph, "Majorstuen", "Grønland", 4);

        RunDistanceTest(graph, "Ullevål stadion", "Tøyen", 8);

        RunDistanceTest(graph, "Majorstuen", "Isolated station", -1);

        RunDistanceTest(graph, "Does not exist", "Majorstuen", -1);

        RunDistanceTest(graph, "Majorstuen", "Does not exist", -1);

        RunIsolatedStationTest(graph);

        RunMissingStartTest(graph);
    }

    private static void RunBfsTest(TransportGraph graph)
    {
        Console.WriteLine("\nBfs from Majorstuen");

        List<string> result = graph.Bfs("Majorstuen");

        List<string> expected = new List<string>
        {
            "Majorstuen",
            "Nationaltheatret",
            "Blindern",
            "Stortinget",
            "Forskningsparken",
            "Jernbanetorget",
            "Ullevål stadion",
            "Grønland",
            "Tøyen"
        };

        Console.WriteLine(
            $"Visit order: {string.Join(" -> ", result)}");

        bool passed = ListsEqual(result, expected);

        Console.WriteLine(
            $"Result: {(passed ? "PASS" : "FAIL")}");
    }

    private static void RunDistanceTest(
        TransportGraph graph,
        string start,
        string target,
        int expected)
    {
        int result = graph.ShortestStops(start, target);

        Console.WriteLine($"{start} -> {target}");

        Console.WriteLine($"Shortest stops: {result}");

        Console.WriteLine($"Expected: {expected}");

        Console.WriteLine(
            $"Result: {(result == expected ? "PASS" : "FAIL")}");

        Console.WriteLine();
    }

    private static void RunIsolatedStationTest(TransportGraph graph)
    {
        Console.WriteLine("BFS from isolated station:");

        List<string> result = graph.Bfs("Isolated station");

        Console.WriteLine(
            $"Visit order: {string.Join(" -> ", result)}");

        bool passed =
            result.Count == 1 &&
            result[0] == "Isolated station";

        Console.WriteLine(
            $"Result: {(passed ? "PASS" : "FAIL")}");
    }

    private static void RunMissingStartTest(TransportGraph graph)
    {
        Console.WriteLine("\nBFS with missing start station:");

        List<string> result = graph.Bfs("Does not exist");

        bool passed = result.Count == 0;

        Console.WriteLine(
            $"Result: {(passed ? "PASS" : "FAIL")}");
    }

    private static bool ListsEqual(
        List<string> first,
        List<string> second)
    {
        if (first.Count != second.Count)
        {
            return false;
        }

        for (int i = 0; i < first.Count; i++)
        {
            if (first[i] != second[i])
            {
                return false;
            }
        }

        return true;
    }
}