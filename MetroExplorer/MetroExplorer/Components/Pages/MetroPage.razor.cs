using Microsoft.AspNetCore.Components;
using Arbeidskrav_1__Modul_1_Algoritmer;

namespace MetroExplorer.Components.Pages;

public partial class MetroPage : ComponentBase
{
    // Stations from the transport network

    private readonly string[] stations =
    {
        "Majorstuen",
        "Nationaltheatret",
        "Stortinget",
        "Jernbanetorget",
        "Grønland",
        "Tøyen",
        "Blindern",
        "Forskningsparken",
        "Ullevål stadion",
        "Isolated station"
    };

    // Selected stations

    private string startStation = "Majorstuen";

    private string targetStation = "Tøyen";


    // BFS and DFS results

    private List<string> bfsOrder = new();

    private List<string> recursiveOrder = new();

    private List<string> iterativeOrder = new();


    // Shortest route results

    private int shortestStops;

    private bool routeExists;

    private bool hasResult = false;


    // Run the existing graph algorithms

    private void RunAlgorithms()
    {
        TransportGraph graph =
            TransportRoutes.BuildGraph();

        // Assignment 4 - BFS

        bfsOrder =
            graph.Bfs(startStation);

        shortestStops =
            graph.ShortestStops(
                startStation,
                targetStation);


        // Assignment 5 - DFS

        recursiveOrder =
            graph.DepthFirstSearchRecursive(
                startStation);

        iterativeOrder =
            graph.DepthFirstSearchIterative(
                startStation);

        routeExists =
            graph.HasRoute(
                startStation,
                targetStation);


        // Display the results on the web page

        hasResult = true;
    }
}