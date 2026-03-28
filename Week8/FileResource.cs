namespace Task;

class FileResource : Resource, IDisposable
{
    public FileResource(string name) : base(name) {}
    public override void Open()
    {
        Console.WriteLine("Network resource is opened");
        IsOpen = true;
    }
    public override void Close()
    {
        Console.WriteLine("Network resource is closed");
        IsOpen = false;
    }
    public void Dispose()
    {
        Close();
    }
}