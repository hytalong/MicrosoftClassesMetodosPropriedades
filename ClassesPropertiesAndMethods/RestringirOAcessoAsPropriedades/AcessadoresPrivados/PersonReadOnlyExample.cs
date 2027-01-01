namespace AcessadoresPrivados;

class PersonReadOnly
{
    private string _name = "N/A";

    // Read-only property (only getter)
    public string Name
    {
        get
        {
            return _name;
        }
    }
}

class TestPersonReadOnly
{
    static void Main()
    {
        PersonReadOnly person = new PersonReadOnly();

        // Can read the property
        Console.WriteLine($"Person Name: {person.Name}");

        // This would cause a compilation error because property is read-only:
        // person.Name = "NewName";
    }
}
