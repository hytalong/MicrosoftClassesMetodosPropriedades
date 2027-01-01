namespace AcessadoresPrivados;

class PersonPrivateSetter
{
    private string _name = "N/A";

    // Property with private setter (can only be set within the class)
    public string Name
    {
        get
        {
            return _name;
        }
        private set
        {
            _name = value;
        }
    }

    // Public method to set the name
    public void SetName(string name)
    {
        Name = name; // Can use the private setter here
    }
}

class TestPersonPrivateSetter
{
    static void Main()
    {
        PersonPrivateSetter person = new PersonPrivateSetter();

        // Can read the property
        Console.WriteLine($"Initial Name: {person.Name}");

        // Use the public method to set the name
        person.SetName("John");
        Console.WriteLine($"After SetName: {person.Name}");

        // This would cause a compilation error because setter is private:
        // person.Name = "Jane";
    }
}
