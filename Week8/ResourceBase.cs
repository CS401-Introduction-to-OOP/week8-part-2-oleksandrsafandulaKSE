namespace Week8;

public abstract class ResourceBase
{
    
    public string Name { get; set; }
    public bool IsOpen { get; set; }

    protected ResourceBase(string name)
    {
        Name = name;
        IsOpen = false;
    }
    public abstract void Open();

    public abstract void Close();
}