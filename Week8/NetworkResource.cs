namespace Week8;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine("Network opened");
    }
    public override void Close()
    {
        IsOpen = false;
        Console.WriteLine("Network closed");
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine("Everything worked well");
    }
}