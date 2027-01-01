namespace UsandoPropriedades;

public class Manager
{
    private string? _name;
    public string Name
    {
        get
        {
            return _name != null ? _name : "NA";
        }
    }
}

class ManagerExample
{
    static void Main()
    {
        Manager manager = new Manager();
        Console.WriteLine($"Manager Name: {manager.Name}");
    }
}
