namespace Arbeidskrav_1__Modul_1_Algoritmer;

public static class TransportRoutes
{
    public static TransportGraph BuildGraph()
    {

        TransportGraph graph = new TransportGraph();
        
        
        graph.AddConnection("Majorstuen", "Nationaltheatret");
        graph.AddConnection("Nationaltheatret", "Stortinget");
        graph.AddConnection("Stortinget", "Jernbanetorget");
        graph.AddConnection("Jernbanetorget", "Grønland");
        graph.AddConnection("Grønland", "Tøyen");
        
        
        graph.AddConnection("Majorstuen", "Blindern");
        graph.AddConnection("Blindern", "Forskningsparken");
        graph.AddConnection("Forskningsparken", "Ullevål stadion");
        
        
        graph.AddStation("Isolated station");
        
        return graph;

    }
}