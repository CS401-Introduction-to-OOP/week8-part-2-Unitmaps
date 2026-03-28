namespace Task;

public abstract class Resource
{
    public string Name {get; protected set;}
    public bool IsOpen {get; protected set;}
    protected Resource(string name) 
    {
        Name = name;
        IsOpen = false;
    }
    public abstract void Close();
    public abstract void Open();
}