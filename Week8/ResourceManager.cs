namespace Week8;

public class ResourceManager<T> where T : Resource
{
    private readonly List<T> _resources = new();
    public void Add(T resource)
    {
        _resources.Add(resource);
        Console.WriteLine("Added resource to list");
    }
    public void OpenAll()
    {
        _resources.ForEach(x => x.Open()); // на різних потоках відкриає кожен елемент
        Console.WriteLine("Opened all resources");
    }
    public void CloseAll()
    {
        _resources.ForEach(x => x.Close()); 
        Console.WriteLine("Closed all resources");
    }
    
}