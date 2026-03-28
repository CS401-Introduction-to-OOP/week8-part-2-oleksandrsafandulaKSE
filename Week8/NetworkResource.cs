namespace Week8;

public class NetworkResource : ResourceBase, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        Open();
        Console.WriteLine("Network opened");
    }
    public override void Close()
    {
        Close();
        Console.WriteLine("Network closed");
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine("Everything did okay");
    }
}