
namespace Arbeidskrav_1__Modul_1_Algoritmer;

public partial class TransportGraph
{
    
    public List<string> DepthFirstSearchRecursive(string startStation)
    {
        List<string> visitOrder = new();

        if (!adjacencyList.ContainsKey(startStation))
            return visitOrder;

        HashSet<string> visited = new();

        DepthFirstSearchRecursive(startStation, visited, visitOrder);

        return visitOrder;
    }

    private void DepthFirstSearchRecursive(
        string station,
        HashSet<string> visited,
        List<string> visitOrder)
    {
        visited.Add(station);
        visitOrder.Add(station);

        foreach (string neighbor in adjacencyList[station])
        {
            if (!visited.Contains(neighbor))
            {
                DepthFirstSearchRecursive(
                    neighbor,
                    visited,
                    visitOrder);
            }
        }
    }

    
    public List<string> DepthFirstSearchIterative(string startStation)
    {
        List<string> visitOrder = new();

        if (!adjacencyList.ContainsKey(startStation))
            return visitOrder;

        Stack<string> stack = new();
        HashSet<string> visited = new();

        stack.Push(startStation);
        visited.Add(startStation);

        while (stack.Count > 0)
        {
            string current = stack.Pop();

            visitOrder.Add(current);

            List<string> neighbors = adjacencyList[current];

            for (int i = neighbors.Count - 1; i >= 0; i--)
            {
                string neighbor = neighbors[i];

                if (visited.Add(neighbor))
                {
                    stack.Push(neighbor);
                }
            }
        }

        return visitOrder;
    }

    
    public bool HasRoute(string startStation, string targetStation)
    {
        if (!adjacencyList.ContainsKey(startStation) ||
            !adjacencyList.ContainsKey(targetStation))
        {
            return false;
        }

        Stack<string> stack = new();
        HashSet<string> visited = new();

        stack.Push(startStation);
        visited.Add(startStation);

        while (stack.Count > 0)
        {
            string current = stack.Pop();

            if (current == targetStation)
            {
                return true;
            }

            foreach (string neighbor in adjacencyList[current])
            {
                if (visited.Add(neighbor))
                {
                    stack.Push(neighbor);
                }
            }
        }

        return false;
    }
}

public static class Assignment5
{
    public static void Run()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("Assignment 5: Depth-First Search");
        Console.WriteLine("========================================");

        
        TransportGraph graph = TransportRoutes.BuildGraph();

        List<string> recursiveOrder =
            graph.DepthFirstSearchRecursive("Majorstuen");

        List<string> iterativeOrder =
            graph.DepthFirstSearchIterative("Majorstuen");

        List<string> bfsOrder =
            graph.Bfs("Majorstuen");

        Console.WriteLine("\nRecursive DFS from Majorstuen");

        Console.WriteLine(
            string.Join(" -> ", recursiveOrder));

        Console.WriteLine("\nIterative DFS from Majorstuen");

        Console.WriteLine(
            string.Join(" -> ", iterativeOrder));

        Console.WriteLine("\nBFS from Majorstuen");

        Console.WriteLine(
            string.Join(" -> ", bfsOrder));

        string[] expectedDfsOrder =
        {
            "Majorstuen",
            "Nationaltheatret",
            "Stortinget",
            "Jernbanetorget",
            "Grønland",
            "Tøyen",
            "Blindern",
            "Forskningsparken",
            "Ullevål stadion"
        };

        
        Test(
            "Recursive DFS has expected order",
            Matches(recursiveOrder, expectedDfsOrder));

        Test(
            "Iterative DFS has expected order",
            Matches(iterativeOrder, expectedDfsOrder));

        Test(
            "Recursive and iterative DFS have same order",
            SameOrder(recursiveOrder, iterativeOrder));

        
        List<string> isolatedRecursive =
            graph.DepthFirstSearchRecursive("Isolated station");

        List<string> isolatedIterative =
            graph.DepthFirstSearchIterative("Isolated station");

        Console.WriteLine("\nDFS from Isolated station");

        Console.WriteLine(
            $"Recursive: {string.Join(" -> ", isolatedRecursive)}");

        Console.WriteLine(
            $"Iterative: {string.Join(" -> ", isolatedIterative)}");

        Test(
            "Recursive DFS visits only Isolated station",
            Matches(
                isolatedRecursive,
                new string[] { "Isolated station" }));

        Test(
            "Iterative DFS visits only Isolated station",
            Matches(
                isolatedIterative,
                new string[] { "Isolated station" }));

        
        Test(
            "Route exists from Majorstuen to Tøyen",
            graph.HasRoute("Majorstuen", "Tøyen"));

        Test(
            "Route exists from Ullevål stadion to Tøyen",
            graph.HasRoute("Ullevål stadion", "Tøyen"));

        Test(
            "No route exists from Majorstuen to Isolated station",
            !graph.HasRoute("Majorstuen", "Isolated station"));

        
        Test(
            "Missing start station returns false",
            !graph.HasRoute("Unknown", "Tøyen"));

        Test(
            "Missing target station returns false",
            !graph.HasRoute("Majorstuen", "Unknown"));

        Test(
            "Recursive DFS with missing start is empty",
            graph.DepthFirstSearchRecursive("Unknown").Count == 0);

        Test(
            "Iterative DFS with missing start is empty",
            graph.DepthFirstSearchIterative("Unknown").Count == 0);

        
        TransportGraph cycleGraph = new();

        cycleGraph.AddConnection("A", "B");
        cycleGraph.AddConnection("B", "C");
        cycleGraph.AddConnection("C", "A");

        List<string> cycleRecursive =
            cycleGraph.DepthFirstSearchRecursive("A");

        List<string> cycleIterative =
            cycleGraph.DepthFirstSearchIterative("A");

        Test(
            "Recursive DFS handles cycles",
            cycleRecursive.Count == 3);

        Test(
            "Iterative DFS handles cycles",
            cycleIterative.Count == 3);

        Console.WriteLine();
    }

    
    private static bool Matches(
        List<string> actual,
        string[] expected)
    {
        if (actual.Count != expected.Length)
        {
            return false;
        }

        for (int i = 0; i < expected.Length; i++)
        {
            if (actual[i] != expected[i])
            {
                return false;
            }
        }

        return true;
    }

    
    private static bool SameOrder(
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

    
    private static void Test(string name, bool condition)
    {
        Console.WriteLine(
            $"{name}: {(condition ? "PASS" : "FAIL")}");
    }
}