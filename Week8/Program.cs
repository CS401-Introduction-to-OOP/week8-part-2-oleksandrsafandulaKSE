
using Week8;

class Program
{
    public static void Main()
    {
        var file = new FileResource("report.txt");
        var network = new NetworkResource("api.company.local");
        var manager = new ResourceManager<Resource>();
        // TODO:
        manager.Add(file);
        manager.Add(network);
        manager.OpenAll();
        
        using (file)
        {
            Console.WriteLine("Performed action on file");
        }

        using (network)
        {
            Console.WriteLine("Performed action on network");
        }
        
        manager.CloseAll();
        
        Console.WriteLine("Done.");
    }
    
}